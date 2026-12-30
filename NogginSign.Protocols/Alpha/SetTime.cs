using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Globalization;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Sets the time on the sign's clock.
/// </summary>
public class SetTime : ISignCommand
{
	private readonly Packet _packet;

	/// <param name="time">The time to set, such as DateTime.Now. The date and seconds are ignored.</param>
	public SetTime(DateTime time)
	{
		_packet = new Packet($"{CommandCodes.WRITE_SPECIAL} {time.ToString("HHmm", CultureInfo.InvariantCulture)}");
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
