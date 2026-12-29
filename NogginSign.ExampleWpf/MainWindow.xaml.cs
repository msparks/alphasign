using EnumsNET;
using NogginSign;
using NogginSign.Constants;
using NogginSign.Exceptions;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NogginSign.ExampleWpf;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
	private static readonly Item<string>[] NamedColours =
	{
		new Item<string>("Red", Colours.RED),
		new Item<string>("Green", Colours.GREEN),
		new Item<string>("Amber", Colours.AMBER),
		new Item<string>("Dim red", Colours.DIM_RED),
		new Item<string>("Dim green", Colours.DIM_GREEN),
		new Item<string>("Brown", Colours.BROWN),
		new Item<string>("Orange", Colours.ORANGE),
		new Item<string>("Yellow", Colours.YELLOW),
		new Item<string>("Rainbow 1", Colours.RAINBOW_1),
		new Item<string>("Rainbow 2", Colours.RAINBOW_2),
		new Item<string>("Mix", Colours.COLOR_MIX),
		new Item<string>("Auto", Colours.AUTOCOLOR),
	};

	/// <summary>
	/// Sends the name of each colour in that colour, instead of the text
	/// </summary>
	private static readonly Item<string> AllColours = new Item<string>("All colours (sends their names instead of your text)", "");

	/// <summary>
	/// Opening a port has no timeout of its own, and can hang on a Bluetooth port with nothing connected
	/// </summary>
	private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(10);

	/// <summary>
	/// Marks where the value goes in the text
	/// </summary>
	private const string ValuePlaceholder = "{}";

	private const int ValueSize = 32;

	private Sign _sign;

	private string _signPortName;

	private bool _isSending;

	/// <summary>
	/// The port of the sign that is showing a text with a value in it, or null if there isn't one
	/// </summary>
	private string _valuePortName;

	public MainWindow()
	{
		InitializeComponent();

		TextPosition.ItemsSource = Enums.GetValues<Position>().Select(p => new Item<Position>(p.AsString(EnumFormat.Description), p)).ToList();
		//TextPosition.DisplayMemberPath = "Name";

		TextMode.ItemsSource = Enums.GetValues<Mode>().Select(p => new Item<Mode>(p.AsString(EnumFormat.Description), p)).ToList();

		TextColour.ItemsSource = new[] { new Item<string>("None", ""), AllColours }.Concat(NamedColours).ToList();

		Loaded += async (sender, e) => await RefreshPorts();
		Closed += (sender, e) => _sign?.Dispose();
	}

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
			ShowStatus($"Could not list the serial ports. {ex.Message}", isError: true);
		}
		finally
		{
			RefreshButton.IsEnabled = true;
		}
	}

	private async void OnSend(object sender, RoutedEventArgs e)
	{
		var colour = TextColour.SelectedItem as Item<string>;
		string text;
		if (colour == AllColours)
		{
			text = String.Join(" ", NamedColours.Select(c => c.Value + c.Name));
		}
		else if (String.IsNullOrWhiteSpace(SignText.Text))
		{
			// Empty text clears the message, so don't add a colour code to it
			text = "";
		}
		else
		{
			text = colour?.Value + SignText.Text;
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

		var answer = MessageBox.Show(this,
			"Sending text with a value in it erases all the messages stored on the sign. Do you want to continue?",
			"Send text with a value", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
		if (answer != MessageBoxResult.OK)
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
			value = new SignString(TextValue.Text, size: ValueSize);
			return true;
		}
		catch (ArgumentException)
		{
			ShowStatus($"The value can't be longer than {ValueSize} characters.", isError: true);
			value = null;
			return false;
		}
	}

	private string SelectedPortName => (SignPort.SelectedItem as SerialPortInfo)?.PortName;

	private void OnTextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateControls();
	}

	private void OnPortChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdateControls();
	}

	private void UpdateControls()
	{
		// The text is set while the window is still being created
		if (!IsInitialized)
		{
			return;
		}

		var canUpdate = _valuePortName != null && _valuePortName == SelectedPortName;
		SendButton.IsEnabled = !_isSending;
		TextValue.IsEnabled = canUpdate || SignText.Text.Contains(ValuePlaceholder);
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
			ShowStatus("Choose the port that the sign is on.", isError: true);
			return false;
		}

		_isSending = true;
		UpdateControls();
		ShowStatus($"Sending to {port.PortName}...");
		try
		{
			var signOutput = await SendInBackground(port.PortName, commands);
			Console.WriteLine($"Sign command: {signOutput}");
			ShowStatus($"{doneMessage} on {port.PortName}.");
			return true;
		}
		catch (Exception ex) when (ex is NogginSignException || ex is TimeoutException)
		{
			ShowStatus(ex.Message, isError: true);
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

	private void ShowStatus(string message, bool isError = false)
	{
		Status.Text = message;
		Status.Foreground = isError ? Brushes.Firebrick : Brushes.Black;
	}
}
