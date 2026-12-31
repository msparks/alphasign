using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

const string Usage = @"Sends test messages to a sign, and reads what is on it.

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
  info --port <name>           Show the sign's details, settings and stored files.
                               Resets the sign's record of serial errors.
  read-text <label> --port <name>
                               Show a text that is stored on the sign. 0 is the message from send.
  read-string <label> --port <name>
                               Show a string that is stored on the sign. string-setup uses 1.

Options for send:
  --position <name>            Such as Fill (default) or MiddleLine
  --mode <name>                Such as NormalAutoMode (default) or NormalHold
  --colour <name>              Such as red or dimgreen
  --bottom <text>              Show this on the bottom line, and the other text on the top line.
                               Both use the same colour and mode, which is NormalHold by default.

Options for everything except ports:
  --dry-run                    Show the packet without sending it. No port is needed.";

var colors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
	["red"] = Colors.RED,
	["green"] = Colors.GREEN,
	["amber"] = Colors.AMBER,
	["dimred"] = Colors.DIM_RED,
	["dimgreen"] = Colors.DIM_GREEN,
	["brown"] = Colors.BROWN,
	["orange"] = Colors.ORANGE,
	["yellow"] = Colors.YELLOW,
	["rainbow1"] = Colors.RAINBOW_1,
	["rainbow2"] = Colors.RAINBOW_2,
	["mix"] = Colors.COLOR_MIX,
	["auto"] = Colors.AUTOCOLOR,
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

		case "info":
			await ShowInfo(ReadOptions(args.Skip(1), "--port", "--dry-run"));
			return 0;

		case "read-text":
			return await ShowText(ReadLabel("read-text A"), ReadOptions(args.Skip(2), "--port", "--dry-run"));

		case "read-string":
			return await ShowString(ReadLabel("read-string 1"), ReadOptions(args.Skip(2), "--port", "--dry-run"));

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

	var color = "";
	if (options.TryGetValue("--colour", out var colorName) && !colors.TryGetValue(colorName, out color))
	{
		throw new ArgumentException($"Unknown colour '{colorName}'. Use one of: {string.Join(", ", colors.Keys)}");
	}

	if (hasBottom)
	{
		return SignText.FromSections(new[]
		{
			// Without a pause here, the bottom line appears straight after the top line
			new TextSection(Speeds.NO_HOLD + color + text, Position.TopLine, mode),
			new TextSection(color + bottomText, Position.BottomLine, mode)
		}, priority: true);
	}

	return new SignText(color + text, position: position, mode: mode, priority: true);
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

	using var sign = await Connect(options);
	foreach (var command in commands)
	{
		Console.WriteLine($"Sent to {options["--port"]}: {sign.Send(command)}");
	}

	// Closing the port can discard data that is still being transmitted
	await Task.Delay(500);
}

static async Task<Sign> Connect(Dictionary<string, string> options)
{
	if (!options.TryGetValue("--port", out var portName))
	{
		throw new ArgumentException("Give the sign's port, such as --port COM6. Use the ports command to list them.");
	}

	var sign = new Sign(portName);
	try
	{
		// Opening a port has no timeout of its own, and can hang on a Bluetooth port with nothing connected
		await Task.Run(sign.Connect).WaitAsync(TimeSpan.FromSeconds(10));
		return sign;
	}
	catch (TimeoutException ex)
	{
		sign.Dispose();
		throw new TimeoutException($"{portName} is not responding. Is the sign on a different port?", ex);
	}
	catch
	{
		sign.Dispose();
		throw;
	}
}

string ReadLabel(string example)
{
	if (args.Length < 2 || args[1].Length != 1)
	{
		throw new ArgumentException($"Give a label, which is one character, such as: {example} --port COM6");
	}
	return args[1];
}

static async Task<int> ShowText(string label, Dictionary<string, string> options)
{
	var request = new ReadText(label);
	if (options.ContainsKey("--dry-run"))
	{
		await Send(options, request);
		return 0;
	}

	using var sign = await Connect(options);
	var text = sign.Read(request);
	if (text.Text.Length == 0)
	{
		return ShowEmpty(sign, label, MemoryFileType.Text);
	}

	Console.WriteLine($"Text:     {ShowCodes(text.Text)}");
	Console.WriteLine($"Position: {text.Position}");
	Console.WriteLine($"Mode:     {text.Mode}");
	return 0;
}

static async Task<int> ShowString(string label, Dictionary<string, string> options)
{
	var request = new ReadString(label);
	if (options.ContainsKey("--dry-run"))
	{
		await Send(options, request);
		return 0;
	}

	using var sign = await Connect(options);
	var value = sign.Read(request);
	if (value.Text.Length == 0)
	{
		return ShowEmpty(sign, label, MemoryFileType.String);
	}

	Console.WriteLine($"String: {ShowCodes(value.Text)}");
	return 0;
}

// The sign gives the same reply for an empty file and one that doesn't exist, so look for it in the memory configuration
static int ShowEmpty(Sign sign, string label, MemoryFileType type)
{
	var name = type.ToString().ToLowerInvariant();
	if (type == MemoryFileType.Text && label == "0")
	{
		Console.WriteLine("There is no priority message");
		return 0;
	}

	if (sign.Read(new ReadMemoryConfiguration()).Any(f => f.Label == label && f.Type == type))
	{
		Console.WriteLine($"The {name} {label} is empty");
		return 0;
	}

	Console.Error.WriteLine($"The sign has no {name} {label}. Use the info command to see what it has.");
	return 1;
}

static async Task ShowInfo(Dictionary<string, string> options)
{
	if (options.ContainsKey("--dry-run"))
	{
		await Send(options, new ReadSerialErrors(), new ReadSignInfo(), new ReadDate(), new ReadDayOfWeek(), new ReadDimensions(),
			new ReadFirmwareVersions(), new ReadMemoryConfiguration(), new ReadRunSequence(), new ReadSignIdentity());
		return;
	}

	using var sign = await Connect(options);

	// First, because a request the sign doesn't have could add an error
	Console.WriteLine($"Serial errors: {sign.Read(new ReadSerialErrors())}");

	var info = sign.Read(new ReadSignInfo());
	Console.WriteLine($"Firmware:      {info.Firmware}, revision {info.FirmwareRevision}, released {info.FirmwareDate} (month and year)");
	if (sign.Read(new ReadFirmwareVersions()) is { } versions)
	{
		Console.WriteLine($"Versions:      {string.Join(", ", versions)}");
	}

	var dimensions = sign.Read(new ReadDimensions());
	Console.WriteLine($"Dimensions:    {(dimensions == null ? "Not reported by this sign" : $"{dimensions.Columns} columns, {dimensions.Rows} rows")}");

	var date = sign.Read(new ReadDate());
	Console.WriteLine($"Clock:         {sign.Read(new ReadDayOfWeek())} {date?.ToString("yyyy-MM-dd") ?? "(date not set)"} {info.Time:hh\\:mm}");
	Console.WriteLine($"Time format:   {(info.TimeFormat == TimeFormat.TwentyFourHour ? "24-hour" : "12-hour")}");
	Console.WriteLine($"Speaker:       {(info.SpeakerEnabled ? "On" : "Off")}");
	Console.WriteLine($"Memory:        {info.Memory.Total} bytes, {info.Memory.Free} unallocated");

	var files = sign.Read(new ReadMemoryConfiguration());
	Console.WriteLine($"Files:         {(files.Count == 0 ? "None" : "")}");
	foreach (var file in files)
	{
		var type = file.Type == MemoryFileType.Unknown ? $"Unknown type {file.TypeCode}" : file.Type.ToString();
		var size = file.Type == MemoryFileType.Picture ? $"{file.Size / 256} high x {file.Size % 256} wide" : $"{file.Size} bytes";
		Console.WriteLine($"  {file.Label}  {type}, {size}{(file.Locked ? ", locked" : "")}");
	}

	var sequence = sign.Read(new ReadRunSequence());
	Console.WriteLine($"Run sequence:  {string.Join(" ", sequence.Labels)} ({sequence.Order}{(sequence.Locked ? ", locked" : "")})");

	// Last, because signs that don't support this don't reply, so it waits for a few seconds
	try
	{
		var identity = sign.Read(new ReadSignIdentity());
		Console.WriteLine($"Type code:     {identity.TypeCode}, address {identity.Address}");
	}
	catch (NogginSignReplyException)
	{
		Console.WriteLine("Type code:     Not reported by this sign");
	}
}

// Shows control codes the way they are sent, such as _1C1 for red
static string ShowCodes(string text)
{
	return Regex.Replace(text, @"[\x00-\x1F]", match => $"_{(int)match.Value[0]:X2}");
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
