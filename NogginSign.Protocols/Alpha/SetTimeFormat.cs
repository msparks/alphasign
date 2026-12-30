using NogginSign.Protocols.Alpha.Constants;
using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Sets whether the sign shows times in 12-hour or 24-hour format.
/// </summary>
public class SetTimeFormat : ISignCommand
{
	private readonly Packet _packet;

	/// <param name="format">The format to use</param>
	public SetTimeFormat(TimeFormat format)
	{
		var code = format switch
		{
			TimeFormat.TwelveHour => "S",
			TimeFormat.TwentyFourHour => "M",
			_ => throw new ArgumentOutOfRangeException(nameof(format), format, "Not a valid time format"),
		};
		_packet = new Packet($"{CommandCodes.WRITE_SPECIAL}'{code}");
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
