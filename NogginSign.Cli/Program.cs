using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;

const string Usage = @"Sends test messages to a sign.

  ports                        List the serial ports
  send <text> --port <name>    Send a message
  clear --port <name>          Clear the message
  beep --port <name>           Make the sign beep
  reset --port <name>          Reset the sign, keeping its messages
  clear-memory --port <name>   Erase all the messages stored on the sign
  clock --port <name>          Set the sign's clock from this computer and show it
  string-setup <text> --port <name>
                               Show text with a string inside it, where {} is.
                               Erases all the messages stored on the sign.
  string-update <value> --port <name>
                               Change the string, without sending the text again

Options for send:
  --position <name>            Such as Fill (default) or MiddleLine
  --mode <name>                Such as NormalAutoMode (default) or NormalHold
  --colour <name>              Such as red or dimgreen
  --bottom <text>              Show this on the bottom line, and the other text on the top line.
                               Both use the same colour and mode, which is NormalHold by default.

Options for everything except ports:
  --dry-run                    Show the packet without sending it. No port is needed.";

var colours = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
	["red"] = Colours.RED,
	["green"] = Colours.GREEN,
	["amber"] = Colours.AMBER,
	["dimred"] = Colours.DIM_RED,
	["dimgreen"] = Colours.DIM_GREEN,
	["brown"] = Colours.BROWN,
	["orange"] = Colours.ORANGE,
	["yellow"] = Colours.YELLOW,
	["rainbow1"] = Colours.RAINBOW_1,
	["rainbow2"] = Colours.RAINBOW_2,
	["mix"] = Colours.COLOR_MIX,
	["auto"] = Colours.AUTOCOLOR,
};

try
{
	switch (args.FirstOrDefault())
	{
		case "ports":
			ReadOptions(args.Skip(1));
			ListPorts();
			return 0;

		case "send":
			if (args.Length < 2 || args[1].Length == 0 || args[1].StartsWith("--"))
			{
				throw new ArgumentException("Give the text to send, such as: send \"Hello\" --port COM6");
			}
			var options = ReadOptions(args.Skip(2), "--port", "--position", "--mode", "--colour", "--bottom", "--dry-run");
			await Send(options, CreateMessage(args[1], options));
			return 0;

		case "clear":
			await SendSimple(new SignText(null, priority: true));
			return 0;

		case "string-setup":
			if (args.Length < 2 || !args[1].Contains("{}"))
			{
				throw new ArgumentException("Give text with {} where the string goes, such as: string-setup \"Temperature: {}\" --port COM6");
			}
			var value = CreateString("-");
			var template = new SignText(args[1].Replace("{}", value.InsertCode), mode: Mode.NormalHold);
			await Send(
				ReadOptions(args.Skip(2), "--port", "--dry-run"),
				new AllocateMemory(template, value),
				value,
				template,
				new SetRunSequence(new[] { template }),
				// A priority message would hide the text
				new SignText(null, priority: true));
			return 0;

		case "string-update":
			if (args.Length < 2 || args[1].StartsWith("--"))
			{
				throw new ArgumentException("Give the new value, such as: string-update 21 --port COM6");
			}
			await Send(ReadOptions(args.Skip(2), "--port", "--dry-run"), CreateString(args[1]));
			return 0;

		case "clock":
			var clockOptions = ReadOptions(args.Skip(1), "--port", "--dry-run");
			var now = DateTime.Now;
			var clockText = $"{ClockCodes.Date(DateFormat.DayOfWeek)} {ClockCodes.TIME} {ClockCodes.Date(DateFormat.DayMonthYearSlashes)}";
			await Send(
				clockOptions,
				new SetDate(now),
				new SetDayOfWeek(now.DayOfWeek),
				new SetTime(now),
				new SetTimeFormat(TimeFormat.TwentyFourHour),
				new SignText(clockText, priority: true));
			return 0;

		case "beep":
			await SendSimple(new Beep());
			return 0;

		case "reset":
			await SendSimple(new SoftReset());
			return 0;

		case "clear-memory":
			await SendSimple(new ClearMemory());
			return 0;

		case null:
		case "help":
		case "--help":
			Console.WriteLine(Usage);
			return 0;

		default:
			throw new ArgumentException($"Unknown command '{args[0]}'. Use --help to see the commands.");
	}
}
catch (Exception ex) when (ex is ArgumentException || ex is NogginSignException || ex is TimeoutException)
{
	Console.Error.WriteLine(ex.Message);
	return 1;
}

static void ListPorts()
{
	var ports = SerialPort.GetPortNames().Distinct().OrderBy(p => p.Length).ThenBy(p => p).ToList();
	Console.WriteLine(ports.Count == 0 ? "No serial ports found" : string.Join(Environment.NewLine, ports));
}

SignText CreateMessage(string text, Dictionary<string, string> options)
{
	var hasBottom = options.TryGetValue("--bottom", out var bottomText);
	if (hasBottom && bottomText.Length == 0)
	{
		throw new ArgumentException("Give the text for the bottom line, such as: --bottom \"World\"");
	}
	if (hasBottom && options.ContainsKey("--position"))
	{
		throw new ArgumentException("Use either --position or --bottom, because --bottom sets the position of both lines");
	}

	var position = options.TryGetValue("--position", out var positionName) ? ParseName<Position>(positionName) : Position.Fill;
	var mode = options.TryGetValue("--mode", out var modeName) ? ParseName<Mode>(modeName) : hasBottom ? Mode.NormalHold : Mode.NormalAutoMode;

	var colour = "";
	if (options.TryGetValue("--colour", out var colourName) && !colours.TryGetValue(colourName, out colour))
	{
		throw new ArgumentException($"Unknown colour '{colourName}'. Use one of: {string.Join(", ", colours.Keys)}");
	}

	if (hasBottom)
	{
		return SignText.FromSections(new[]
		{
			// Without a pause here, the bottom line appears straight after the top line
			new TextSection(Speeds.NO_HOLD + colour + text, Position.TopLine, mode),
			new TextSection(colour + bottomText, Position.BottomLine, mode)
		}, priority: true);
	}

	return new SignText(colour + text, position: position, mode: mode, priority: true);
}

Task SendSimple(ISignCommand command)
{
	return Send(ReadOptions(args.Skip(1), "--port", "--dry-run"), command);
}

// The size is fixed when string-setup allocates it, so setting it here rejects updates that are too long
static SignString CreateString(string value)
{
	return new SignString(value, size: 32);
}

static async Task Send(Dictionary<string, string> options, params ISignCommand[] commands)
{
	if (options.ContainsKey("--dry-run"))
	{
		foreach (var command in commands)
		{
			Console.WriteLine($"Not sent: {new FakeSign().Send(command)}");
		}
		return;
	}

	if (!options.TryGetValue("--port", out var portName))
	{
		throw new ArgumentException("Give the sign's port, such as --port COM6. Use the ports command to list them.");
	}

	using var sign = new Sign(portName);
	try
	{
		// Opening a port has no timeout of its own, and can hang on a Bluetooth port with nothing connected
		await Task.Run(sign.Connect).WaitAsync(TimeSpan.FromSeconds(10));
	}
	catch (TimeoutException ex)
	{
		throw new TimeoutException($"{portName} is not responding. Is the sign on a different port?", ex);
	}

	foreach (var command in commands)
	{
		Console.WriteLine($"Sent to {portName}: {sign.Send(command)}");
	}

	// Closing the port can discard data that is still being transmitted
	await Task.Delay(500);
}

static Dictionary<string, string> ReadOptions(IEnumerable<string> arguments, params string[] allowed)
{
	var options = new Dictionary<string, string>();
	var remaining = new Queue<string>(arguments);
	while (remaining.Count > 0)
	{
		var name = remaining.Dequeue();
		if (!allowed.Contains(name))
		{
			throw new ArgumentException($"Unknown option '{name}'. Use --help to see the options.");
		}

		if (name == "--dry-run")
		{
			options[name] = "";
		}
		else if (remaining.Count > 0 && !remaining.Peek().StartsWith("--"))
		{
			options[name] = remaining.Dequeue();
		}
		else
		{
			throw new ArgumentException($"{name} needs a value");
		}
	}
	return options;
}

static T ParseName<T>(string name) where T : struct, Enum
{
	var match = Enum.GetNames<T>().FirstOrDefault(n => n.Equals(name, StringComparison.OrdinalIgnoreCase));
	return match != null
		? Enum.Parse<T>(match)
		: throw new ArgumentException($"Unknown {typeof(T).Name.ToLowerInvariant()} '{name}'. Use one of: {string.Join(", ", Enum.GetNames<T>())}");
}
