# NogginSign

NogginSign is a .NET Standard library for
[Alpha American](http://www.alpha-american.com/) LED signs. It implements the
[Alpha Sign Communications Protocol](https://alpha-american.com/alpha-manuals/M-Protocol.pdf).

The library is the `NogginSign.Protocols` project. The types for Alpha signs are in the `NogginSign.Protocols.Alpha`
namespace, and `NogginSign.Protocols` has the ones that other protocols could share, such as `ISign` and `FakeSign`.

The [protocol notes](docs/protocol.md) explain what is sent to the sign, with an example of each part in C#.

[Read the AlphaSign Docs](https://alphasign.readthedocs.io/en/latest/)

![TeleCaster Sign displaying a message using NogginSign.](NogginSign.jpg)

## Connecting the sign

Connect the sign's three wires to a 9-pin RS232 (DE-9) male plug:

| Pin | Signal | Wire   |
|-----|--------|--------|
| 2   | RX     | Green  |
| 3   | TX     | Yellow |
| 5   | GND    | Blue   |

Leave the other pins unconnected.

![Wiring diagram of the RS232 plug: pin 2 to green, pin 3 to yellow, pin 5 to blue](docs/images/rs232-wiring.svg)

The pins are mirrored on the back of the plug, where you attach the wires. Most plugs also have
tiny numbers next to the pins, so check those before soldering.

1. Unplug the sign and the computer end of the cable.
2. Connect the three wires as shown above.
3. Plug the cable into the computer's serial port, or a USB to RS232 adapter.
4. Turn the sign on and send a message using the [example app](#example-app) or the [command line tool](#command-line-tool).

NogginSign connects at 38400 baud, with 8 data bits, no parity and 1 stop bit. Choose the
sign's port in the example app, or pass its name to `Sign`, such as `new Sign("COM6")`.

If nothing appears on the sign, check that the green and yellow wires are on the right pins. They are
easy to mix up, because the pins are mirrored on the back of the plug.

Only use RS232 levels. A USB to TTL serial adapter (3.3 V or 5 V) isn't the same thing and won't work.

## Example app

`NogginSign.ExampleWinUI` is a WinUI 3 app for Windows that writes messages and sends them to a sign. It
needs the .NET 10 SDK. Run it from the root of this repository:

```
dotnet run --project NogginSign.ExampleWinUI
```

Type your message on the sign at the top. It shows the message's text and colour, but not its mode or
position. Put `{}` in the message to show a value there, which you can then update without sending the
message again.

Turn on "Two lines" to type a top line and a bottom line, each with its own colour and mode.

## Command line tool

`NogginSign.Cli` sends test messages to a sign and reads what is on it. It needs the .NET 10 SDK. Run it from the root of
this repository:

```
dotnet run --project NogginSign.Cli -- ports
dotnet run --project NogginSign.Cli -- send "Hello" --port COM6
dotnet run --project NogginSign.Cli -- send "Hello" --port COM6 --colour red --mode NormalHold --position MiddleLine
dotnet run --project NogginSign.Cli -- send "Hello" --bottom "World" --port COM6
dotnet run --project NogginSign.Cli -- clear --port COM6
dotnet run --project NogginSign.Cli -- beep --port COM6
dotnet run --project NogginSign.Cli -- reset --port COM6
dotnet run --project NogginSign.Cli -- clear-memory --port COM6
dotnet run --project NogginSign.Cli -- clock --port COM6
dotnet run --project NogginSign.Cli -- string-setup "Temperature: {}" --port COM6
dotnet run --project NogginSign.Cli -- string-update 21 --port COM6
dotnet run --project NogginSign.Cli -- info --port COM6
dotnet run --project NogginSign.Cli -- read-text A --port COM6
dotnet run --project NogginSign.Cli -- read-string 1 --port COM6
```

`ports` lists the serial ports, `send` shows a message and `clear` removes it. Add `--bottom` to `send` to
show a [second line](#two-lines). `beep` makes the sign
beep and `reset` restarts it without losing its messages. `clear-memory` erases all the messages
stored on the sign, without asking first.

`clock` sets the sign's [clock](#date-and-time) from the computer's, then shows the day, time and date.

`string-setup` and `string-update` try out [strings](#strings). `string-setup` also erases all the
messages stored on the sign.

`info` shows the sign's firmware, settings, memory and stored files. `read-text` and `read-string` show one
of those files. Use `read-text 0` for the message from `send`. Control codes are shown the way they are
sent, such as `_1C1` for red.

Add `--dry-run` to any command except `ports` to see the packet without sending it, which doesn't
need a port. Use `--help` to see all the options.

## Colours

Use `SignMarkup` to colour parts of a message with tags:

```csharp
var markup = new SignMarkup(defaultColor: Colors.GREEN);
var text = markup.Convert("Hello <color value=\"red\">big</color> world");
sign.Send(new SignText(text, priority: true));
```

The value is six hex digits, such as `FF8800`, or one of these names: `red`, `green`, `amber`, `dimred`,
`dimgreen`, `brown`, `orange`, `yellow`, `rainbow1`, `rainbow2`, `mix` or `auto`. Not every sign has every
colour. The manual lists hex colours as Alpha 3.0 only, and other signs may show the digits as text. An Aspect
TeleCaster does, so use a name if you aren't sure.

- Tags can be nested. Closing one goes back to the colour around it, or to the default colour if there isn't one.
- The end of a line closes any tags that are still open.
- The default colour isn't added to text before the first tag. It is `Colors.AUTOCOLOR` if you don't choose one.
- Tags with mistakes in them are left in the message, so you can see them on the sign.
- To show a tag as text, use `&lt;`, `&gt;` and `&amp;` for `<`, `>` and `&`.

For messages with [several sections](#two-lines), convert them together, so that a colour doesn't carry on into
the next one:

```csharp
var sections = markup.ConvertSections(new[]
{
    new TextSection("<color value='red'>Hello</color>", Position.TopLine, Mode.NormalHold),
    new TextSection("World", Position.BottomLine, Mode.NormalHold)
});
sign.Send(SignText.FromSections(sections, priority: true));
```

You can also put the codes from `Colors` straight into a message, as the next example does.

## Two lines

If your sign is tall enough, one message can show a top line and a bottom line at the same time. Each
section has its own position and mode:

```csharp
sign.Send(SignText.FromSections(new[]
{
    new TextSection($"{Speeds.NO_HOLD}{Colors.RED}Hello", Position.TopLine, Mode.NormalHold),
    new TextSection($"{Colors.GREEN}World", Position.BottomLine, Mode.NormalHold)
}, priority: true));
```

The sign shows the sections in order and pauses after each one. `Speeds.NO_HOLD` removes the pause after
the top line, so the bottom line appears straight after it.

Two separate priority messages don't do this, because the second one replaces the first.

Sections with the same position are shown one after the other, and then repeat. Other lines stay as they
are, so this keeps "Top" on the top line while the bottom line switches between "One" and "Two":

```csharp
sign.Send(SignText.FromSections(new[]
{
    new TextSection("Top", Position.TopLine, Mode.NormalHold),
    new TextSection("One", Position.BottomLine, Mode.NormalHold),
    new TextSection("Two", Position.BottomLine, Mode.NormalHold)
}, priority: true));
```

## Strings

A string is a value inside a text that you can change without sending the text again. The sign needs
memory for both before you send them:

```csharp
using var sign = new Sign("COM6");
sign.Connect();

var temperature = new SignString("20", size: 10);
var text = new SignText($"Temperature: {temperature.InsertCode}");

sign.Send(new AllocateMemory(text, temperature));
sign.Send(temperature);
sign.Send(text);
sign.Send(new SetRunSequence(new[] { text }));

// Later, change only the string
sign.Send(new SignString("21", size: 10));
```

`AllocateMemory` replaces the sign's whole memory and erases its messages, so allocate every text and
string you need together. Each one needs a different label. The default is `A` for texts and `1` for
strings.

Sizes are fixed when memory is allocated. If you set a size, you get an exception when the data is
too long for it. A priority message hides other texts until it is cleared.

## Pictures

A picture is stored on the sign and shown inside a text. Draw it with one character for each pixel, such as `0` for
off, `1` for red, `2` for green and `3` for amber. This shows a smiling face with "Hi" beside it:

```csharp
using var sign = new Sign("COM6");
sign.Connect();

var face = new SignPicture([
    "0000033333300000",
    "0003333333333000",
    "0033333333333300",
    "0333333333333330",
    "0333223333223330",
    "3333223333223333",
    "3333333333333333",
    "3333333333333333",
    "3333333333333333",
    "3331333333331333",
    "3331133333311333",
    "0333113333113330",
    "0333311111133330",
    "0033333333333300",
    "0003333333333000",
    "0000033333300000"
], label: "B");
var text = new SignText($"{Charsets.FULL_HEIGHT_STD}{face.InsertCode} Hi", mode: Mode.NormalHold);

sign.Send(new AllocateMemory(text, face));
sign.Send(face);
sign.Send(text);
sign.Send(new SetRunSequence(new[] { text }));
sign.Send(new SignText(null, priority: true)); // Clear any priority message, which would hide the picture
```

As with strings, `AllocateMemory` erases the sign's messages, so include everything you need in it.

A picture is shown at the height of the text's font. `FULL_HEIGHT_STD` lets this one use all 16 rows of a 16 pixel high
sign. Without it, the picture is only 8 pixels high.

The `[...]` syntax needs C# 12. Use `new[] { ... }` in older versions. The
[protocol notes](docs/protocol.md#pictures) have the other colours and the size limits.

## Date and time

Set the sign's clock, then use `ClockCodes` to show it in a message:

```csharp
var now = DateTime.Now;
sign.Send(new SetDate(now));
sign.Send(new SetDayOfWeek(now.DayOfWeek));
sign.Send(new SetTime(now));
sign.Send(new SetTimeFormat(TimeFormat.TwentyFourHour));

sign.Send(new SignText($"{ClockCodes.TIME} {ClockCodes.Date(DateFormat.DayMonthYearSlashes)}"));
```

According to the Python library, the sign doesn't move on to the next date by itself, so set the date
each day.

## Read from the sign

`Read` asks the sign what is on it and how it is set up:

```csharp
SignText message = sign.Read(new ReadText(priority: true));
SignText text = sign.Read(new ReadText("A"));
SignString value = sign.Read(new ReadString("1"));
SignInfo info = sign.Read(new ReadSignInfo());
```

Connect only one sign when you read. If it doesn't reply properly, you get a `NogginSignReplyException`.

The [protocol notes](docs/protocol.md#read-from-the-sign) list everything you can read. Not every sign supports all
of it.

## Differences from the Python library

This library was forked from the Python library [alphasign](https://alphasign.readthedocs.io/en/latest/).

The default position and mode of a message are different. `SignText` uses `Position.Fill` and
`Mode.NormalAutoMode`, but Python uses the middle line and rotate. To match Python, use
`new SignText("Hello", position: Position.MiddleLine, mode: Mode.NormalRotate)`.

## Licence

[BSD-3-Clause](LICENSE.md). The original Python library is by Matt Sparks and contributors.
