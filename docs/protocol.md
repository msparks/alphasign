# Alpha protocol notes

How to talk to an Alpha LED sign, and how to do it with NogginSign.

These are our own notes, so that this project doesn't depend on the manufacturer's documents staying
online. They cover what NogginSign uses, not the whole protocol. See [Sources](#sources) for the manual.

- [How a message gets to the sign](#how-a-message-gets-to-the-sign)
- [Show a message](#show-a-message)
- [Positions](#positions)
- [Modes](#modes)
- [Several sections in one message](#several-sections-in-one-message)
- [Colours, fonts and speed](#colours-fonts-and-speed)
- [Store several messages](#store-several-messages)
- [Values that change](#values-that-change)
- [Pictures](#pictures)
- [Clock](#clock)
- [Beep, reset and clear](#beep-reset-and-clear)
- [Read from the sign](#read-from-the-sign)
- [Commands NogginSign doesn't have](#commands-nogginsign-doesnt-have)
- [Things to watch out for](#things-to-watch-out-for)
- [What we have checked on a real sign](#what-we-have-checked-on-a-real-sign)
- [Sources](#sources)

The examples use a `sign` that is already connected:

```csharp
using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;

using var sign = new Sign("COM6");
sign.Connect();
```

Under each example is what it sends. To see this without a sign, use `new FakeSign()`. Its `Send` returns
the packet and doesn't send anything.

## How a message gets to the sign

Everything sent to a sign is a packet:

| Part | Sent as | Meaning |
|---|---|---|
| Start of header | `_01` | A packet is starting |
| Type code | `Z` | Which kind of sign it is for. `Z` is all of them. |
| Address | `00` | Which sign it is for, as two hex digits. `00` is all of them. |
| Start of text | `_02` | The command is next |
| Command code | `A` | What to do, from the table below |
| Data | | Depends on the command |
| End of transmission | `_04` | The packet is finished |

NogginSign always uses type `Z` and address `00`, so every sign on the cable gets the message.

| Command | Meaning | In NogginSign |
|---|---|---|
| `A` | Write a text | `SignText` |
| `G` | Write a string | `SignString` |
| `E` | Special functions, such as the clock and memory | `AllocateMemory`, `SetTime`, `Beep` and others |
| `B`, `H`, `F` | Read a text, a string or a special function | `ReadText`, `ReadString`, `ReadTime` and [others](#read-from-the-sign) |
| `I` | Write a small picture | `SignPicture` |
| `K`, `M` | Write an RGB or large picture | Not supported |

### Control codes

Characters below hex 20 are control codes. There are three ways to send them, and NogginSign uses the
"3-byte" way: an underscore, then the code as two hex digits. Escape, which is hex 1B, is sent as `_1B`.

The usual "1-byte" way sends the code itself, and starts each packet with five null characters so that the
sign can work out the baud rate. The 3-byte way leaves them out, so the sign and the computer must already
be using the same speed.

### Serial settings

NogginSign uses 38400 baud, 8 data bits, no parity and 1 stop bit.

| Protocol version | Year | Fastest baud rate | Data format |
|---|---|---|---|
| EZ KEY II | 1991 | 4800 | 7 data bits, even parity, 2 stop bits |
| Alpha 1.0 | 1995 | 9600 | The same, or 8 data bits, no parity, 1 stop bit |
| Alpha 2.0 | 2001 | 38400 | Either |
| Alpha 3.0 | 2003 | 38400 | Either |

The manual lists BetaBrite signs, and most others from before 2001, as Alpha 1.0 or older. They may not work
at 38400 baud, and NogginSign has no setting for this yet.

## Show a message

The simplest message is a priority message. It hides everything else, and needs no setting up:

```csharp
sign.Send(new SignText("Hello", mode: Mode.NormalHold, priority: true));
```

```text
_01Z00_02A0_1B0bHello_04
```

After the command code `A`, the data is:

| Part | Here | Meaning |
|---|---|---|
| Label | `0` | Where to store it. `0` is the priority message. |
| Escape | `_1B` | A position and mode are next |
| Position | `0` | Fill |
| Mode | `b` | Hold |
| Text | `Hello` | |

It stays until you send an empty one, and then the sign goes back to its stored messages:

```csharp
sign.Send(new SignText(null, priority: true));
```

```text
_01Z00_02A0_04
```

A priority message has room for 125 bytes, including the codes inside it. NogginSign doesn't check this.

## Positions

| Position | Code | Where the text goes |
|---|---|---|
| `MiddleLine` | space | Centred vertically |
| `TopLine` | `"` | From the top, leaving at least one line free |
| `BottomLine` | `&` | Straight after the top line's text |
| `Fill` | `0` | All the lines, centred vertically |
| `Left` | `1` | The left side. Alpha 3.0 only. |
| `Right` | `2` | The right side. Alpha 3.0 only. |

A one-line sign ignores the position. The line between top and bottom stays where it is until something uses
the middle or fill position.

## Modes

The mode is how the text appears.

| Mode | Code | | Mode | Code |
|---|---|---|---|---|
| `NormalRotate` | `a` | | `NormalWipeRight` | `l` |
| `NormalHold` | `b` | | `NormalScroll` | `m` |
| `NormalFlash` | `c` | | `NormalAutoMode` | `o` |
| `NormalRollUp` | `e` | | `NormalRollIn` | `p` |
| `NormalRollDown` | `f` | | `NormalRollOut` | `q` |
| `NormalRollLeft` | `g` | | `NormalWipeIn` | `r` |
| `NormalRollRight` | `h` | | `NormalWipeOut` | `s` |
| `NormalWipeUp` | `i` | | `NormalCompressedRotate` | `t` |
| `NormalWipeDown` | `j` | | `NormalExplode` (Alpha 3.0) | `u` |
| `NormalWipeLeft` | `k` | | `NormalClock` (Alpha 3.0) | `v` |

- **Rotate** moves the text from right to left. **Hold** keeps it still. **Auto** lets the sign choose.
- **Roll** pushes the old message out of the way. **Wipe** draws over it.
- **Clock** is a wipe that goes round clockwise. It doesn't show the time.

Special modes and graphics are `n` followed by another character:

| Mode | Code | | Mode | Code |
|---|---|---|---|---|
| `SpecialTwinkle` | `n0` | | `SpecialTrumpetAnimation` | `nB` |
| `SpecialSparkle` | `n1` | | `SpecialCycleColors` | `nC` |
| `SpecialSnow` | `n2` | | `GraphicThankYou` | `nS` |
| `SpecialInterlock` | `n3` | | `GraphicNoSmoking` | `nU` |
| `SpecialSwitch` | `n4` | | `GraphicDontDrinkDrive` | `nV` |
| `SpecialSlide` | `n5` | | `GraphicRunningAnimal` | `nW` |
| `SpecialSpray` | `n6` | | `GraphicFishAnimation` | `nW` |
| `SpecialStarburst` | `n7` | | `GraphicFireworks` | `nX` |
| `SpecialWelcome` | `n8` | | `GraphicTurboCar` | `nY` |
| `SpecialSlotMachine` | `n9` | | `GraphicBalloonAnimation` | `nY` |
| `SpecialNewsFlash` | `nA` | | `GraphicCherryBomb` | `nZ` |

Two pairs share a code. Which one you see depends on the sign.

The graphics are animations and can't show text. To show text after one, add another section:

```csharp
sign.Send(SignText.FromSections(new[]
{
    new TextSection(" ", mode: Mode.GraphicFireworks),
    new TextSection("Happy New Year", mode: Mode.NormalHold)
}, priority: true));
```

```text
_01Z00_02A0_1B0nX _1B0bHappy New Year_04
```

The space is there because NogginSign leaves out sections that have no text.

## Several sections in one message

A message can have more than one position and mode, each followed by its text. The sign shows them in order,
then starts again.

### Two lines at the same time

```csharp
sign.Send(SignText.FromSections(new[]
{
    new TextSection(Speeds.NO_HOLD + "Top", Position.TopLine, Mode.NormalHold),
    new TextSection("Bottom", Position.BottomLine, Mode.NormalHold)
}, priority: true));
```

```text
_01Z00_02A0_1B"b_09Top_1B&bBottom_04
```

The sign pauses after each section. `NO_HOLD` removes the pause, so the bottom line follows straight away. It
has no effect on the rotate and compressed rotate modes.

### A heading with changing text below it

Sections in the same position take turns, and the other line stays as it is:

```csharp
sign.Send(SignText.FromSections(new[]
{
    new TextSection("Top", Position.TopLine, Mode.NormalHold),
    new TextSection("One", Position.BottomLine, Mode.NormalHold),
    new TextSection("Two", Position.BottomLine, Mode.NormalHold)
}, priority: true));
```

```text
_01Z00_02A0_1B"bTop_1B&bOne_1B&bTwo_04
```

### One message after another

```csharp
sign.Send(SignText.FromSections(new[]
{
    new TextSection("Hello", Position.Fill, Mode.NormalRollLeft),
    new TextSection("World", Position.Fill, Mode.NormalFlash)
}, priority: true));
```

```text
_01Z00_02A0_1B0gHello_1B0cWorld_04
```

## Colours, fonts and speed

These are codes inside the text. They change everything after them:

```csharp
var text = $"{Colors.RED}Red {Colors.GREEN}green {Charsets.WIDE_ON}wide{Charsets.WIDE_OFF} {Characters.HEART}";
sign.Send(new SignText(text, mode: Mode.NormalHold, priority: true));
```

```text
_01Z00_02A0_1B0b_1C1Red _1C2green _1D01wide_1D00 _08l_04
```

| Codes | Class | What they do |
|---|---|---|
| `_1C` and a character | `Colors` | Colour. `Colors.Rgb("FF8800")` is Alpha 3.0 only, and other signs may show the digits as text. |
| `_1A` and a character | `Charsets` | Font, such as `SEVEN_HIGH_STD` |
| `_1D`, a character, then `1` or `0` | `Charsets` | Turns a style on or off, such as `WIDE_ON` |
| `_1E` and `0` or `1` | `Charsets` | `PROPORTIONAL` or `FIXED_WIDTH` characters |
| `_07` and `1` or `0` | `Charsets` | `FLASH_ON` or `FLASH_OFF` |
| `_15` to `_19` | `Speeds` | `SPEED_1` (slowest) to `SPEED_5` (fastest) |
| `_09` | `Speeds` | `NO_HOLD`, for no pause |
| `_08` and a character | `Characters`, `Counters` | A symbol, or the value of one of the sign's counters |
| `_0C` | `PacketConstants.NP` | New page |
| `_0D` | `PacketConstants.CR` | New line |

Not every sign has every colour, font and style. The manual says the symbols in `Characters` only work on BetaBrite 1036,
AlphaPremiere 9000 and AlphaEclipse signs. On other signs, use a small [picture](#pictures) instead.

`SignMarkup` turns tags into colour codes. The sign has no code for going back to the previous colour, so it sends
that colour again when a tag is closed:

```csharp
var markup = new SignMarkup(defaultColor: Colors.GREEN);
sign.Send(new SignText(markup.Convert("Hello <color value='red'>big</color> world"), mode: Mode.NormalHold, priority: true));
```

```text
_01Z00_02A0_1B0bHello _1C1big_1C2 world_04
```

This puts two lines in one section. They share a mode, but can have different colours:

```csharp
sign.Send(new SignText($"{Colors.RED}Hello{PacketConstants.CR}{Colors.GREEN}World", mode: Mode.NormalHold, priority: true));
```

```text
_01Z00_02A0_1B0b_1C1Hello_0D_1C2World_04
```

## Store several messages

The sign can store texts and show them in turn, even after the computer is disconnected. First tell it how
much room each one needs, then send them, then say what order to show them in:

```csharp
var first = new SignText("First", "A", mode: Mode.NormalHold);
var second = new SignText("Second", "B", mode: Mode.NormalRollLeft);

sign.Send(new AllocateMemory(first, second));
sign.Send(first);
sign.Send(second);
sign.Send(new SetRunSequence(new[] { first, second }));
sign.Send(new SignText(null, priority: true));
```

```text
_01Z00_02E$AAU0044FFFFBAU0044FFFF_04
_01Z00_02AA_1B0bFirst_04
_01Z00_02AB_1B0gSecond_04
_01Z00_02E.TUAB_04
_01Z00_02A0_04
```

The last one clears any priority message, which would hide the others.

**`AllocateMemory` erases every message on the sign**, so include everything you need in one go.
Text `A` is there from the start, so if that is all you need you can send it without allocating anything.

Each file in the memory table is 11 characters:

| Part | First file | Meaning |
|---|---|---|
| Label | `A` | One character. Don't use `0`, which is the priority message. |
| Type | `A` | `A` for a text, `B` for a string, `D` for a [picture](#pictures) |
| Keyboard | `U` | `U` if the sign's remote control can change it, `L` if it can't. Strings must be `L`. |
| Size | `0044` | Bytes to reserve, in hex. This is 68: 64 for the text, and 4 for its position and mode. |
| Times | `FFFF` | When to show a text. `FF` is always. Strings use `0000`. |

In the run sequence, `T` follows each text's times, and `U` lets the remote control change the order.

## Values that change

Sending a text makes the sign blank for a moment. To change part of a message without that, put a string
inside the text and send only the string:

```csharp
var temperature = new SignString("20", size: 10);
var text = new SignText($"Temperature: {Charsets.FIXED_WIDTH}{temperature.InsertCode}", mode: Mode.NormalHold);

sign.Send(new AllocateMemory(text, temperature));
sign.Send(temperature);
sign.Send(text);
sign.Send(new SetRunSequence(new[] { text }));
sign.Send(new SignText(null, priority: true));

// Later, change only the value
sign.Send(new SignString("21", size: 10));
```

```text
_01Z00_02E$AAU0044FFFF1BL000A0000_04
_01Z00_02G120_04
_01Z00_02AA_1B0bTemperature: _1E1_101_04
_01Z00_02E.TUA_04
_01Z00_02A0_04
_01Z00_02G121_04
```

`_101` is where the string goes: code `_10`, then the string's label, which is `1`.

- A string holds up to 125 bytes. Its label can't be `0` or `?`.
- Fixed width characters, and values that are always the same length, stop the rest of the text from moving
  when the value changes.
- Strings can have colours, but the two rainbow colours don't work in them.

## Pictures

A small picture can be up to 31 pixels high and 255 wide. Like a string, it is stored on the sign and shown by a
text:

```csharp
var picture = new SignPicture(["00200", "02020", "22222"], label: "B");
var text = new SignText(picture.InsertCode, mode: Mode.NormalHold);

sign.Send(new AllocateMemory(text, picture));
sign.Send(picture);
sign.Send(text);
sign.Send(new SetRunSequence(new[] { text }));
sign.Send(new SignText(null, priority: true));
```

```text
_01Z00_02E$AAU0044FFFFBDU03054000_04
_01Z00_02IB030500200_0D02020_0D22222_0D_04
_01Z00_02AA_1B0b_14B_04
_01Z00_02E.TUA_04
_01Z00_02A0_04
```

This shows only a green triangle, because the text has nothing else in it. Each row has one character for each pixel:

| Code | Colour | | Code | Colour |
|---|---|---|---|---|
| `0` | Off | | `5` | Dim green |
| `1` | Red | | `6` | Brown |
| `2` | Green | | `7` | Orange |
| `3` | Amber | | `8` | Yellow |
| `4` | Dim red | | | |

The `["00200", ...]` syntax needs C# 12. Use `new[] { "00200", ... }` in older versions.

To show a picture among words, put its insert code where you want it in the text:

```csharp
var heart = new SignPicture([
    "0110110",
    "1111111",
    "1111111",
    "1111111",
    "0111110",
    "0011100",
    "0001000"
], label: "B");
var text = new SignText($"I {heart.InsertCode} LEDs", mode: Mode.NormalHold);

sign.Send(new AllocateMemory(text, heart));
sign.Send(heart);
sign.Send(text);
sign.Send(new SetRunSequence(new[] { text }));
```

```text
_01Z00_02E$AAU0044FFFFBDU07074000_04
_01Z00_02IB07070110110_0D1111111_0D1111111_0D1111111_0D0111110_0D0011100_0D0001000_0D_04
_01Z00_02AA_1B0bI _14B LEDs_04
_01Z00_02E.TUA_04
```

This shows a red heart between "I" and "LEDs".

`Emoji` has some drawings to start with, so you could also make that heart like this:

```csharp
var heart = new SignPicture(Emoji.HEART, label: "B");
```

Use `WithColor` to change the main colour of an emoji, or of any other picture:

```csharp
var heart = new SignPicture(Emoji.HEART, label: "B").WithColor(PixelColor.Green);
```

It changes the main colour, which is the one with the most pixels, and keeps the accents. For example, a green `CAR` still
has amber wheels. To make the whole picture one colour, use `WithColor(PixelColor.Green, keepAccents: false)`.

The colour is part of the stored picture, so to show the same emoji in two colours, make two pictures with different
labels.

The emojis are all 7 pixels high, to match normal text, and only use red, green and amber:

![The 44 emojis as they are drawn on the sign, with their names](images/emojis.svg)

These are the names to use, with the standard emoji that each one is based on:

| Group | | | | |
|---|---|---|---|---|
| Faces | 🙂 `SMILE` | 😃 `LAUGH` | 😉 `WINK` | 😎 `COOL` |
|  | 😍 `HEART_EYES` | 😐 `NEUTRAL` | 😮 `SURPRISED` | 🙁 `SAD` |
|  | 😠 `ANGRY` | 💀 `SKULL` | 👻 `GHOST` | 👽 `ALIEN` |
| Weather | ☀️ `SUN` | 🌙 `MOON` | ☁️ `CLOUD` | 🌧️ `RAIN` |
|  | ⚡ `LIGHTNING` | ❄️ `SNOWFLAKE` | ☂️ `UMBRELLA` | 🌈 `RAINBOW` |
| Nature | 🔥 `FIRE` | 🌲 `TREE` | 🌸 `FLOWER` | 🐱 `CAT` |
|  | 🐟 `FISH` |  |  |  |
| Objects | 🏠 `HOUSE` | 🚗 `CAR` | 🚀 `ROCKET` | ☕ `COFFEE` |
|  | 🎂 `CAKE` | 🎁 `GIFT` | 🔔 `BELL` | 🏆 `TROPHY` |
|  | 🎵 `MUSICAL_NOTE` |  |  |  |
| Symbols | ❤️ `HEART` | ⭐ `STAR` | 👍 `THUMBS_UP` | ✔️ `CHECK_MARK` |
|  | ❌ `CROSS_MARK` | ⚠️ `WARNING` | ⬆️ `ARROW_UP` | ⬇️ `ARROW_DOWN` |
|  | ⬅️ `ARROW_LEFT` | ➡️ `ARROW_RIGHT` |  |  |

- **Memory table:** the size is the height, then the width, as two hex digits each. After it is the number of colours:
  `1000` for one, `2000` for three or `4000` for eight. Set this with the `colors` parameter.
- **Picture packet:** after `I` and the label are the same height and width, then the rows. Each row ends with `_0D`.
- **Showing it:** `_14B` is where the picture goes: code `_14`, then the picture's label.
- **Tall pictures:** the sign we tried shows a picture at the height of the text's font. If it is taller than normal
  text, put `Charsets.FULL_HEIGHT_STD` before the insert code.
- **Pause:** the sign needs at least 100 ms between the width and the first row. `Sign` does this for you.

The sign goes blank while it receives a picture, so this isn't suitable for smooth animation.

## Clock

Set the sign's clock, then put the time and date in a message:

```csharp
var now = new DateTime(2026, 12, 29, 20, 45, 0);
sign.Send(new SetTime(now));
sign.Send(new SetDate(now));
sign.Send(new SetDayOfWeek(now.DayOfWeek));
sign.Send(new SetTimeFormat(TimeFormat.TwentyFourHour));

var text = $"{ClockCodes.Date(DateFormat.DayOfWeek)} {ClockCodes.TIME}";
sign.Send(new SignText(text, mode: Mode.NormalHold, priority: true));
```

```text
_01Z00_02E 2045_04
_01Z00_02E;122926_04
_01Z00_02E&3_04
_01Z00_02E'M_04
_01Z00_02A0_1B0b_0B9 _13_04
```

| Command | Data |
|---|---|
| `E` and a space | The time as `HHmm`, always 24-hour |
| `E;` | The date as `MMddyy` |
| `E&` | The day of the week, from `1` for Sunday to `7` for Saturday |
| `E'` | `S` for 12-hour or `M` for 24-hour |

The sign moves on to the next day of the week at midnight. The manual doesn't say that about the date, and the
Python library says it doesn't, so set the date each day.

## Beep, reset and clear

```csharp
sign.Send(new Beep(frequency: 128, duration: 0.5, repeat: 2));
sign.Send(new SoftReset());
sign.Send(new ClearMemory());
```

```text
_01Z00_02E(28052_04
_01Z00_02E,_04
_01Z00_02E$_04
```

- **Beep** is `E(2`, then the frequency (`80`, two hex digits), the length in tenths of a second (`5`) and the
  number of repeats (`2`). Many signs can't receive anything while they beep, so wait for it to finish.
- **Soft reset** restarts the sign and keeps its messages.
- **Clear memory** erases every message. `Sign` waits a second afterwards to let the sign finish.

## Read from the sign

`Read` asks the sign for something and waits for its reply:

```csharp
SignText text = sign.Read(new ReadText("A"));
```

```text
_01Z00_02BA_04
```

That is the request in the 3-byte format, to match the other examples. `Read` really sends it in the 1-byte
format, for the reason below.

| Request | Command | Result |
|---|---|---|
| `ReadText` | `B` and a label | `SignText`. Label `0` is the priority message. |
| `ReadString` | `H` and a label | `SignString` |
| `ReadMemoryConfiguration` | `F$` | A list of `MemoryFile`, with each label, type and size |
| `ReadRunSequence` | `F.` | `RunSequence` |
| `ReadTime` | `F` and a space | `TimeSpan` |
| `ReadDate` | `F;` | `DateTime?`, which is null if the date was never set |
| `ReadDayOfWeek` | `F&` | `DayOfWeek` |
| `ReadTimeFormat` | `F'` | `TimeFormat` |
| `ReadSpeakerEnabled` | `F!` | `bool` |
| `ReadSignInfo` | `F"` | `SignInfo`, with the firmware, clock, speaker and memory |
| `ReadMemoryPool` | `F#` | `MemoryPool` |
| `ReadSerialErrors` | `F*` | `SerialErrors`. Reading them also resets them. |
| `ReadDimensions` | `FU1` | `SignDimensions`, or null if the sign doesn't support this |
| `ReadFirmwareVersions` | `Fv` | A list of versions, or null if the sign doesn't support this |
| `ReadSignIdentity` | `F-` | `SignIdentity`, with the type and address. This also resets the serial errors. |

Connect only one sign when you read. If there is no reply, or it is incomplete or has the wrong checksum, `Read`
throws a `NogginSignReplyException`.

### Replies

A reply uses the command code for writing, so it looks like the command that would set the same value. Asking for
the day of the week, `F&`, on a Friday returns this:

```text
<NUL x 20><SOH>000<STX>E&6<ETX>00A6<EOT>
```

`00A6` is a checksum. It is the sum of every byte from `STX` to `ETX`, including both, as four hex digits.

The sign we tried replies in the format of the request. In the 3-byte format, an underscore in a message could be
mistaken for the start of a control code, so `Read` uses the 1-byte format.

### Copy what is on a sign

You can send back what you read. A reply doesn't include the size of a text or string, so get that from the memory
configuration:

```csharp
foreach (var file in sign.Read(new ReadMemoryConfiguration()))
{
    if (file.Type == MemoryFileType.Text)
    {
        var text = sign.Read(new ReadText(file.Label));
        Console.WriteLine($"{file.Label}: {text.Text} ({file.Size} bytes)");
    }
}
```

- The size of a text includes its position and mode, so it is 4 more than the `size` of the `SignText` that NogginSign
  allocated.
- If a text has several sections, `Position` and `Mode` are for the first one. The codes for the others are in `Text`.
- A label that doesn't exist gives the same reply as an empty text or string. The memory configuration shows which
  labels exist.
- Characters that aren't ASCII are read correctly, but `Send` changes them to `?`.

### Without a sign

`FakeSign` gives the replies you put in its queue:

```csharp
var fake = new FakeSign();
fake.Replies.Enqueue(Encoding.ASCII.GetBytes("\u0001000\u0002E&6\u000300A6\u0004"));
var day = fake.Read(new ReadDayOfWeek()); // Friday
```

## Commands NogginSign doesn't have

`ISignCommand` only needs a `ToString` that returns the packet, so you can add your own. The speaker is off by
default, and `E!` turns it on:

```csharp
sign.Send(new EnableSpeaker());

class EnableSpeaker : ISignCommand
{
    public override string ToString() => "_01Z00_02E!00_04";
}
```

```text
_01Z00_02E!00_04
```

Use `_` and two hex digits for control codes. To turn the speaker off, send `FF` instead of `00`.

The manual also covers larger pictures, showing texts at set times, dimming, counters and sending checksums.

## Things to watch out for

- **Reading back too soon:** the sign can take a moment to report a new value, and gives the old one until then. On
  a TeleCaster it was up to 1.4 seconds for the time, and half a second for the date and the day of the week.
- **Underscores:** the sign treats `_` as the start of a control code, so NogginSign sends the ones in your text as
  `_5F`. Do the same if you write your own `ISignCommand`, because a plain `_` can lose the whole message.
- **Accents and symbols:** `Sign` sends plain ASCII, so characters such as `é` and `£` arrive as `?`.
- **New lines:** use `PacketConstants.NEWLINE` or `PacketConstants.CR`, which are both hex 0D. Don't use
  `PacketConstants.LF` or `\n`, which are hex 0A. The manual gives no meaning to that.
- **Counters:** they need a sign with the counter upgrade. Counters use texts `1` to `5` for the messages they
  show when they reach their target, so on those signs include them when you allocate memory.

## What we have checked on a real sign

We used an Aspect TeleCaster, a two-line sign with firmware XDF 4.31, at 38400 baud.

[Several sections in one message](#several-sections-in-one-message):

- Top and bottom lines show together.
- Sections with the same position take turns, and the other line stays as it is.

Colours, using `SignMarkup`:

- Red, green and amber work, including nested tags and different colours on the top and bottom lines.
- Text with no colour code has a colour that keeps changing. `Colors.AUTOCOLOR` goes back to that.
- `Colors.Rgb` doesn't work. The sign shows the digits as text, so `Colors.Rgb("00FF00")` before `K` shows `00FF00K`.
  It still stores the code, so the message reads back the same as it was sent.

[Reading from the sign](#read-from-the-sign):

- Every request works except the three below.
- `FU1` and `Fv` reply with `*** NOT SUPPORTED ***`.
- `F-` gets no reply, so `ReadSignIdentity` only follows the manual.
- The sign answers to type codes `b`, which is a 4160C in the manual, and `2`, for two-line signs. It also answers to
  `A`, which isn't in the manual, and to the codes for all signs: `Z`, `?` and `!`.
- It answers at every address, so it seems to ignore them.
- A priority message with sections, colours and underscores reads back the same as it was sent.
- A string reads back correctly, before and after its value is changed.
- The position and mode count towards the size of a text. If a text is too long for its space, the sign reports an illegal
  command and leaves the text empty.
- After `AllocateMemory` and `SetRunSequence`, the sign reports the text and the run sequence as locked (`L`), although
  NogginSign sends them as unlocked (`U`). We don't know why.

Symbols:

- None of the 22 symbols in `Characters` show, although the sign stores their codes and reports no error.

[Pictures](#pictures):

- Pictures up to the largest size, 31 x 255, were stored and read back the same, apart from the colours below.
- It only stores three colours. It changes dim red to red, dim green to green, and brown, orange and yellow to amber.
- A picture 16 pixels high shows only 8 pixels high with the default font, and full height after
  `Charsets.FULL_HEIGHT_STD`. `Charsets.DOUBLE_HIGH_ON` makes no difference.
- A priority message can show a stored picture.
- A picture and text can be side by side, including a picture between words.

The rest comes from the manual and the Python library. The packets shown are what NogginSign sends, but that
doesn't mean every sign supports them. Please add to this list when you try something.

## Sources

- *Alpha Sign Communications Protocol*, document 9708-8061, by Adaptive Micro Systems. These notes were checked
  against revision F (March 10, 2006). Search for the document number if these links stop working:
  - [Revision F, from Alpha American](https://www.alpha-american.com/alpha-manuals/M-Protocol.pdf) (slow to download)
  - [Revision E, from an MIT alumni page](https://alumni.media.mit.edu/~aggelos/papers/alphasign.pdf)
- [alphasign](https://github.com/msparks/alphasign), the Python library by Matt Sparks that NogginSign is based on.

The manual is copyrighted and can't be shared without permission, so please don't add a copy to this repository.
