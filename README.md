# NogginSign

NogginSign will be a .NET Standard library for
[Alpha American](http://www.alpha-american.com/) LED signs, such as the
[Betabrite](http://www.betabrite.com/). It implements the
[Alpha Communications Protocol](http://www.alpha-american.com/p-alpha-communications-protocol.html).

[Read the Docs](https://alphasign.readthedocs.io/en/latest/)

![Betabrite Prisom displaying the time and temperature updated by a program using the alphasign library.](http://farm9.staticflickr.com/8010/7151560649_2d5f04955b.jpg)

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
4. Turn the sign on and send a message using the example app or the [command line tool](#command-line-tool).

NogginSign connects at 38400 baud, with 8 data bits, no parity and 1 stop bit. Choose the
sign's port in the example app, or pass its name to `Sign`, such as `new Sign("COM6")`.

If nothing appears on the sign, check that the green and yellow wires are on the right pins. They are
easy to mix up, because the pins are mirrored on the back of the plug.

Only use RS232 levels. A USB to TTL serial adapter (3.3 V or 5 V) isn't the same thing and won't work.

## Command line tool

`NogginSign.Cli` sends test messages to a sign. It needs the .NET 10 SDK. Run it from the root of
this repository:

```
dotnet run --project NogginSign.Cli -- ports
dotnet run --project NogginSign.Cli -- send "Hello" --port COM6
dotnet run --project NogginSign.Cli -- send "Hello" --port COM6 --colour red --mode NormalHold --position MiddleLine
dotnet run --project NogginSign.Cli -- clear --port COM6
```

`ports` lists the serial ports, `send` shows a message and `clear` removes it. Add `--dry-run` to
`send` or `clear` to see the packet without sending it, which doesn't need a port. Use `--help` to
see all the options.

## Differences from the Python library

This library was forked from the Python library [alphasign](https://alphasign.readthedocs.io/en/latest/).

The default position and mode of a message are different. `SignText` uses `Position.Fill` and
`Mode.NormalAutoMode`, but Python uses the middle line and rotate. To match Python, use
`new SignText("Hello", position: Position.MiddleLine, mode: Mode.NormalRotate)`.
