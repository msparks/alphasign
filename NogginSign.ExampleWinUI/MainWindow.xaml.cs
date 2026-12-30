using EnumsNET;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Windows.Graphics;

namespace NogginSign.ExampleWinUI;

/// <summary>
/// Writes messages and sends them to a sign
/// </summary>
public sealed partial class MainWindow : Window
{
	/// <summary>
	/// Opening a port has no timeout of its own, and can hang on a Bluetooth port with nothing connected
	/// </summary>
	private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(10);

	private const int ValueSize = 32;

	private const int WindowWidth = 800;

	private const int WindowHeight = 640;

	private Sign _sign;

	private string _signPortName;

	private bool _isSending;

	private readonly Brush _frameBrush;

	/// <summary>
	/// The port of the sign that is showing a text with a value in it, or null if there isn't one
	/// </summary>
	private string _valuePortName;

	public MainWindow()
	{
		InitializeComponent();
		SetUpWindow();
		_frameBrush = SignFrame.BorderBrush;

		var positions = Enums.GetValues<Position>().Select(p => new Item<Position>(p.AsString(EnumFormat.Description), p)).ToList();
		TextPosition.ItemsSource = positions;
		TextPosition.SelectedItem = positions.First(p => p.Value == Position.Fill);

		var modes = Enums.GetValues<Mode>().Select(m => new Item<Mode>(m.AsString(EnumFormat.Description), m)).ToList();
		TopMode.ItemsSource = modes;
		TopMode.SelectedItem = modes.First(m => m.Value == Mode.NormalAutoMode);
		BottomMode.ItemsSource = modes;
		BottomMode.SelectedItem = modes.First(m => m.Value == Mode.NormalHold);

		var colours = new[] { SignColour.None, SignColour.All }.Concat(SignColour.Named).ToList();
		SetUpLine(TopLine, TopColour, colours);
		SetUpLine(BottomLine, BottomColour, colours);
		TopLine.Text = "What would you like to say";
		ShowLines();

		ValueText.TextChanged += (sender, e) => TopLine.Value = BottomLine.Value = ValueText.Text;
		SignPort.SelectionChanged += (sender, e) => UpdateControls();
		UpdateControls();

		Root.Loaded += async (sender, e) => await RefreshPorts();
		Closed += (sender, e) => _sign?.Dispose();
	}

	private void SetUpLine(SignLine line, ComboBox colourBox, List<SignColour> colours)
	{
		colourBox.ItemsSource = colours;
		colourBox.SelectedItem = SignColour.None;
		colourBox.SelectionChanged += (sender, e) =>
		{
			line.Colour = colourBox.SelectedItem as SignColour;
			UpdateControls();
		};

		line.TextChanged += (sender, e) => UpdateControls();
		line.IsEditingChanged += (sender, e) => SignFrame.BorderBrush = TopLine.IsEditing || BottomLine.IsEditing
			? (Brush)Application.Current.Resources["AccentFillColorDefaultBrush"]
			: _frameBrush;
	}

	private void SetUpWindow()
	{
		ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);

		// Windows 10 doesn't have Mica, so it keeps the plain background
		if (MicaController.IsSupported())
		{
			SystemBackdrop = new MicaBackdrop();
			Root.Background = null;
		}

		// AppWindow sizes are in physical pixels
		var scale = GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(this)) / 96.0;
		var workArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
		AppWindow.Resize(new SizeInt32(
			Math.Min((int)(WindowWidth * scale), workArea.Width),
			Math.Min((int)(WindowHeight * scale), workArea.Height)));
	}

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(IntPtr hwnd);

	private async void OnRefreshPorts(object sender, RoutedEventArgs e)
	{
		await RefreshPorts();
	}

	private async Task RefreshPorts()
	{
		var selectedPortName = (SignPort.SelectedItem as SerialPortInfo)?.PortName;

		RefreshButton.IsEnabled = false;
		try
		{
			var ports = await Task.Run(SerialPortInfo.GetAll);
			SignPort.ItemsSource = ports;
			SignPort.SelectedItem = ports.FirstOrDefault(p => p.PortName == selectedPortName) ?? ports.FirstOrDefault();
			ShowStatus(ports.Count == 0 ? "No serial ports found. Plug in the sign and press Refresh." : "");
		}
		catch (Exception ex)
		{
			ShowStatus($"Could not list the serial ports. {ex.Message}", InfoBarSeverity.Error);
		}
		finally
		{
			RefreshButton.IsEnabled = true;
		}
	}

	private async void OnSend(object sender, RoutedEventArgs e)
	{
		var sections = CreateSections();
		if (HasValue)
		{
			await SendTextWithValue(sections);
			return;
		}

		var isClearing = sections.All(s => s.Text.Length == 0);
		var command = SignText.FromSections(sections, priority: true);
		if (await SendCommands(isClearing ? "Cleared the message" : "Sent", command))
		{
			// The value's text is now hidden or cleared
			_valuePortName = null;
			UpdateControls();
		}
	}

	private List<TextSection> CreateSections()
	{
		if (!IsTwoLines)
		{
			var position = (TextPosition.SelectedItem as Item<Position>)?.Value ?? Position.Fill;
			return new List<TextSection> { CreateSection(TopLine, position, TopMode) };
		}

		var top = CreateSection(TopLine, Position.TopLine, TopMode);
		var bottom = CreateSection(BottomLine, Position.BottomLine, BottomMode);
		if (top.Text.Length > 0 && bottom.Text.Length > 0)
		{
			// Without a pause here, the bottom line appears straight after the top line
			top = new TextSection(Speeds.NO_HOLD + top.Text, top.Position, top.Mode);
		}
		return new List<TextSection> { top, bottom };
	}

	private static TextSection CreateSection(SignLine line, Position position, ComboBox modeBox)
	{
		var mode = (modeBox.SelectedItem as Item<Mode>)?.Value ?? Mode.NormalAutoMode;
		return new TextSection(line.ToSignText(), position, mode);
	}

	/// <summary>
	/// Sends the text and its value separately, so that the value can be updated later
	/// </summary>
	private async Task SendTextWithValue(IEnumerable<TextSection> sections)
	{
		if (!TryCreateValue(out var value))
		{
			return;
		}

		var dialog = new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Erase the sign's messages?",
			Content = "Sending text with a value in it erases all the messages stored on the sign.",
			PrimaryButtonText = "Erase and send",
			CloseButtonText = "Cancel",
			DefaultButton = ContentDialogButton.Close
		};
		if (await dialog.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}

		var portName = SelectedPortName;
		var message = SignText.FromSections(sections.Select(s =>
			new TextSection(s.Text.Replace(SignLine.ValuePlaceholder, value.InsertCode), s.Position, s.Mode)));
		var isSent = await SendCommands("Sent the text and its value",
			new AllocateMemory(message, value),
			value,
			message,
			new SetRunSequence(new[] { message }),
			// A priority message would hide the text
			new SignText(null, priority: true));

		// If this failed part way through, the sign's memory may not have room for the value
		_valuePortName = isSent ? portName : null;
		UpdateControls();
	}

	private async void OnUpdateValue(object sender, RoutedEventArgs e)
	{
		if (TryCreateValue(out var value))
		{
			await SendCommands("Updated the value", value);
		}
	}

	private bool TryCreateValue(out SignString value)
	{
		try
		{
			// The size is fixed when the value is first sent, so setting it here rejects updates that are too long
			value = new SignString(ValueText.Text, size: ValueSize);
			return true;
		}
		catch (ArgumentException)
		{
			ShowStatus($"The value can't be longer than {ValueSize} characters.", InfoBarSeverity.Error);
			value = null;
			return false;
		}
	}

	private string SelectedPortName => (SignPort.SelectedItem as SerialPortInfo)?.PortName;

	private bool IsTwoLines => TwoLinesSwitch.IsOn;

	/// <summary>
	/// Is there a value in any of the lines that will be sent
	/// </summary>
	private bool HasValue => TopLine.HasValue || (IsTwoLines && BottomLine.HasValue);

	private void OnTwoLinesToggled(object sender, RoutedEventArgs e)
	{
		// Auto mode changes how the text is shown, so hold both lines to show them at the same time
		if (IsTwoLines && (TopMode.SelectedItem as Item<Mode>)?.Value == Mode.NormalAutoMode)
		{
			TopMode.SelectedItem = TopMode.Items.OfType<Item<Mode>>().First(m => m.Value == Mode.NormalHold);
		}

		ShowLines();
		UpdateControls();
	}

	private void ShowLines()
	{
		var bottomVisibility = IsTwoLines ? Visibility.Visible : Visibility.Collapsed;
		BottomLine.Visibility = bottomVisibility;
		LineDivider.Visibility = bottomVisibility;
		BottomColour.Visibility = bottomVisibility;
		BottomMode.Visibility = bottomVisibility;
		BottomRow.Height = new GridLength(IsTwoLines ? 1 : 0, GridUnitType.Star);

		// The lines set the position
		TextPosition.Visibility = IsTwoLines ? Visibility.Collapsed : Visibility.Visible;
		TopColour.Header = IsTwoLines ? "Top colour" : "Colour";
		TopMode.Header = IsTwoLines ? "Top mode" : "Mode";

		if (IsTwoLines)
		{
			TopLine.SetUp("Top line", "Top line", maxPreviewLines: 1);
			BottomLine.SetUp("Bottom line", "Bottom line", maxPreviewLines: 1);
		}
		else
		{
			TopLine.SetUp("Message", "Type a message, or leave empty to clear the sign", maxPreviewLines: 3);
		}
	}

	private void UpdateControls()
	{
		var canUpdate = _valuePortName != null && _valuePortName == SelectedPortName;
		SendButton.IsEnabled = !_isSending;
		ValueText.IsEnabled = canUpdate || HasValue;
		UpdateButton.IsEnabled = canUpdate && !_isSending;
	}

	/// <summary>
	/// Sends commands to the chosen port and shows what happened
	/// </summary>
	/// <returns>Whether they were all sent</returns>
	private async Task<bool> SendCommands(string doneMessage, params ISignCommand[] commands)
	{
		if (!(SignPort.SelectedItem is SerialPortInfo port))
		{
			ShowStatus("Choose the port that the sign is on.", InfoBarSeverity.Error);
			return false;
		}

		_isSending = true;
		UpdateControls();
		ShowStatus($"Sending to {port.PortName}...");
		try
		{
			var signOutput = await SendInBackground(port.PortName, commands);
			Console.WriteLine($"Sign command: {signOutput}");
			ShowStatus($"{doneMessage} on {port.PortName}.", InfoBarSeverity.Success);
			return true;
		}
		catch (Exception ex) when (ex is NogginSignException || ex is TimeoutException)
		{
			ShowStatus(ex.Message, InfoBarSeverity.Error);
			return false;
		}
		finally
		{
			_isSending = false;
			UpdateControls();
		}
	}

	private async Task<string> SendInBackground(string portName, ISignCommand[] commands)
	{
		if (_sign == null || _signPortName != portName)
		{
			_sign?.Dispose();
			_sign = new Sign(portName);
			_signPortName = portName;
		}

		var sign = _sign;
		var sending = Task.Run(() =>
		{
			if (!sign.Connected)
			{
				sign.Connect();
			}
			return String.Join(" ", commands.Select(sign.Send));
		});

		if (await Task.WhenAny(sending, Task.Delay(SendTimeout)) != sending)
		{
			// The attempt can't be cancelled, so leave it to finish and use a new connection next time
			_sign = null;
			_ = sending.ContinueWith(t =>
			{
				_ = t.Exception;
				sign.Dispose();
			}, TaskScheduler.Default);
			throw new TimeoutException($"{portName} is not responding. Is the sign on a different port?");
		}

		return await sending;
	}

	private void ShowStatus(string message, InfoBarSeverity severity = InfoBarSeverity.Informational)
	{
		Status.Message = message;
		Status.Severity = severity;
		Status.IsOpen = message.Length > 0;
	}
}
