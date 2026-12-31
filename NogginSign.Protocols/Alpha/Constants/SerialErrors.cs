using System;

namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// Problems the sign had with what it received since the errors were last reset
/// </summary>
[Flags]
public enum SerialErrors
{
	None = 0,

	/// <summary>Not used on most signs</summary>
	Parity = 0x01,

	/// <summary>Usually the wrong baud rate</summary>
	Framing = 0x02,

	Timeout = 0x04,

	/// <summary>The sign received more than it had room for</summary>
	Overflow = 0x08,

	Checksum = 0x10,

	/// <summary>A command, label or special function that the sign doesn't have</summary>
	IllegalCommand = 0x20
}
