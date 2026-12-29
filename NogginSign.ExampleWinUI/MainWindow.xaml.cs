using EnumsNET;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using NogginSign.Constants;
using NogginSign.Exceptions;
using System;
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
	private static readonly uint[] Rainbow = { 0xFF3B30, 0xFFB000, 0xFFE600, 0x3CE04A };

	/// <summary>
	/// The sign chooses the colour, so preview it as plain white
	/// </summary>
	private readonly SignColour _noColour = new SignColour("None", "", 0xF2F2F2);

	/// <summary>
	/// Sends the name of each colour in that colour, instead of the message
	/// </summary>
	private readonly SignColour _allColours = new SignColour("All colours", "", Rainbow);

	private readonly SignColour[] _namedColours =
	{
		new SignColour("Red", Colours.RED, 0xFF3B30),
		new SignColour("Green", Colours.GREEN, 0x3CE04A),
		new SignColour("Amber", Colours.AMBER, 0xFFB000),
		new SignColour("Dim red", Colours.DIM_RED, 0xA82A22),
		new SignColour("Dim green", Colours.DIM_GREEN, 0x258A2E),
		new SignColour("Brown", Colours.BROWN, 0xA8682C),
		new SignColour("Orange", Colours.ORANGE, 0xFF7A1A),
		new SignColour("Yellow", Colours.YELLOW, 0xFFE600),
		new SignColour("Rainbow 1", Colours.RAINBOW_1, Rainbow),
		new SignColour("Rainbow 2", Colours.RAINBOW_2, Rainbow),
		new SignColour("Mix", Colours.COLOR_MIX, Rainbow),
		new SignColour("Auto", Colours.AUTOCOLOR, Rainbow),
	};

	/// <summary>
	/// Opening a port has no timeout of its own, and can hang on a Bluetooth port with nothing connected
	/// </summary>
	private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(10);

	/// <summary>
	/// Marks where the value goes in the text
	/// </summary>
	private const string ValuePlaceholder = "{}";

	private const int ValueSize = 32;

	private const int WindowWidth = 800;

	private const int WindowHeight = 580;

	private Sign _sign;

	private string _signPortName;

	private bool _isSending;

	private bool _isEditingMessage;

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
		TextMode.ItemsSource = modes;
		TextMode.SelectedItem = modes.First(m => m.Value == Mode.NormalAutoMode);

		TextColour.ItemsSource = new[] { _noColour, _allColours }.Concat(_namedColours).ToList();
		TextColour.SelectedItem = _noColour;

		MessageText.TextChanged += (sender, e) => UpdateControls();
		MessageText.GotFocus += (sender, e) => OnMessageFocusChanged(true);
		MessageText.LostFocus += (sender, e) => OnMessageFocusChanged(false);
		ValueText.TextChanged += (sender, e) => UpdatePreview();
		TextColour.SelectionChanged += (sender, e) => UpdateControls();
		SignPort.SelectionChanged += (sender, e) => UpdateControls();
		UpdateControls();

		Root.Loaded += async (sender, e) => await RefreshPorts();
		Closed += (sender, e) => _sign?.Dispose();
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
		var colour = TextColour.SelectedItem as SignColour;
		string text;
		if (colour == _allColours)
		{
			text = String.Join(" ", _namedColours.Select(c => c.Code + c.Name));
		}
		else if (String.IsNullOrWhiteSpace(MessageText.Text))
		{
			// Empty text clears the message, so don't add a colour code to it
			text = "";
		}
		else
		{
			text = colour?.Code + MessageText.Text;
		}

		var position = (TextPosition.SelectedItem as Item<Position>)?.Value
			?? Position.Fill;

		var mode = (TextMode.SelectedItem as Item<Mode>)?.Value
			?? Mode.NormalAutoMode;

		if (text.Contains(ValuePlaceholder))
		{
			await SendTextWithValue(text, position, mode);
			return;
		}

		var command = new SignText(text, position: position, mode: mode, priority: true);
		if (await SendCommands(text.Length == 0 ? "Cleared the message" : "Sent", command))
		{
			// The value's text is now hidden or cleared
			_valuePortName = null;
			UpdateControls();
		}
	}

	/// <summary>
	/// Sends the text and its value separately, so that the value can be updated later
	/// </summary>
	private async Task SendTextWithValue(string text, Position position, Mode mode)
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
		var message = new SignText(text.Replace(ValuePlaceholder, value.InsertCode), position: position, mode: mode);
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

	private void UpdateControls()
	{
		var canUpdate = _valuePortName != null && _valuePortName == SelectedPortName;
		SendButton.IsEnabled = !_isSending;
		// The names of the colours are sent instead of the message
		MessageText.IsEnabled = TextColour.SelectedItem != _allColours;
		ValueText.IsEnabled = canUpdate || (MessageText.IsEnabled && MessageText.Text.Contains(ValuePlaceholder));
		UpdateButton.IsEnabled = canUpdate && !_isSending;
		UpdatePreview();
	}

	private void OnMessageFocusChanged(bool isFocused)
	{
		_isEditingMessage = isFocused;
		SignFrame.BorderBrush = isFocused ? (Brush)Application.Current.Resources["AccentFillColorDefaultBrush"] : _frameBrush;
		UpdatePreview();
	}

	/// <summary>
	/// Shows roughly what the sign will look like, apart from the mode and position.
	/// The message box does this itself, unless it can't show what the sign will.
	/// </summary>
	private void UpdatePreview()
	{
		var colour = TextColour.SelectedItem as SignColour ?? _noColour;
		// A text box can't draw gradients, so those are only shown when the message isn't being edited
		var isGradient = colour.Brush is GradientBrush;
		MessageText.Foreground = isGradient ? _noColour.Brush : colour.Brush;

		var isAllColours = colour == _allColours;
		var isPreviewShown = isAllColours || (!_isEditingMessage && MessageText.Text.Length > 0
			&& (isGradient || MessageText.Text.Contains(ValuePlaceholder)));
		Preview.Visibility = isPreviewShown ? Visibility.Visible : Visibility.Collapsed;
		// Keep the message box in place, so that it can still be clicked
		MessageText.Opacity = isPreviewShown ? 0 : 1;

		Preview.Inlines.Clear();
		if (isAllColours)
		{
			Preview.FontSize = 20;
			foreach (var namedColour in _namedColours)
			{
				Preview.Inlines.Add(new Run { Text = namedColour.Name + " ", Foreground = namedColour.Brush });
			}
		}
		else if (isPreviewShown)
		{
			Preview.FontSize = MessageText.FontSize;
			Preview.Foreground = colour.Brush;
			Preview.Inlines.Add(new Run { Text = MessageText.Text.Replace(ValuePlaceholder, ValueText.Text) });
		}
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
