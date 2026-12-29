using NogginSign;
using NogginSign.Constants;
using NogginSign.Exceptions;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;

const string Usage = @"Sends test messages to a sign.

  ports                        List the serial ports
  send <text> --port <name>    Send a message
  clear --port <name>          Clear the message

Options for send:
  --position <name>            Such as Fill (default) or MiddleLine
  --mode <name>                Such as NormalAutoMode (default) or NormalHold
  --colour <name>              Such as red or dimgreen

Options for send and clear:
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
			var options = ReadOptions(args.Skip(2), "--port", "--position", "--mode", "--colour", "--dry-run");
			await Send(CreateMessage(args[1], options), options);
			return 0;

		case "clear":
			var clearOptions = ReadOptions(args.Skip(1), "--port", "--dry-run");
			await Send(new SignText(null, priority: true), clearOptions);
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
	var position = options.TryGetValue("--position", out var positionName) ? ParseName<Position>(positionName) : Position.Fill;
	var mode = options.TryGetValue("--mode", out var modeName) ? ParseName<Mode>(modeName) : Mode.NormalAutoMode;

	var colour = "";
	if (options.TryGetValue("--colour", out var colourName) && !colours.TryGetValue(colourName, out colour))
	{
		throw new ArgumentException($"Unknown colour '{colourName}'. Use one of: {string.Join(", ", colours.Keys)}");
	}

	return new SignText(colour + text, position: position, mode: mode, priority: true);
}

static async Task Send(ISignCommand command, Dictionary<string, string> options)
{
	if (options.ContainsKey("--dry-run"))
	{
		Console.WriteLine($"Not sent: {new FakeSign().Send(command)}");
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

	var packet = sign.Send(command);

	// Closing the port can discard data that is still being transmitted
	await Task.Delay(500);
	Console.WriteLine($"Sent to {portName}: {packet}");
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
