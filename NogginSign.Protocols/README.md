# NogginSign.Protocols

Control LED signs from .NET using the **Alpha Sign Communications Protocol**, over a serial (RS232) port. It is for
[Alpha American](http://www.alpha-american.com/) and compatible signs.

This is an unofficial library, and isn't affiliated with the sign manufacturer.

```csharp
using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;

using var sign = new Sign("COM6");
sign.Connect();
sign.Send(new SignText($"{Colors.RED}Hello", priority: true));
```

To see what would be sent without a sign, use `new FakeSign()`. Its `Send` returns the packet and doesn't send
anything.

## What it supports

- Messages with colours, fonts, speeds, modes and positions
- Colour tags, such as `<color value="red">Hello</color>`, using `SignMarkup`
- Several sections in one message, such as a top and a bottom line
- Stored texts and strings, so you can change a value without sending the whole message again
- Small pictures, such as logos and icons
- Setting the sign's clock, and showing the time and date
- Beep, reset and clear memory
- Reading stored texts and strings, settings, and details such as the firmware and memory

It can't connect to a sign directly by USB. A USB to RS232 adapter works,
because it is a serial port.

Messages with several sections, setting the clock and most of the reading have been tested on an Aspect TeleCaster. The other features follow the protocol manual
and the original Python library, and not every sign supports all of them.

## More information

- [Connecting the sign, two line messages, strings and the clock](https://github.com/nogginbox/NogginSign#readme)
- [Notes on the Alpha protocol, with examples](https://github.com/nogginbox/NogginSign/blob/main/docs/protocol.md)
