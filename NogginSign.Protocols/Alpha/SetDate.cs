using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Globalization;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Sets the date on the sign's clock. Use <see cref="SetDayOfWeek"/> to set the day of the week.
/// According to the Python library, the sign doesn't move on to the next date by itself, so this must be sent each day.
/// </summary>
public class SetDate : ISignCommand
{
	private readonly Packet _packet;

	/// <param name="date">The date to set, such as DateTime.Today. The time is ignored.</param>
	public SetDate(DateTime date)
	{
		_packet = new Packet($"{CommandCodes.WRITE_SPECIAL};{date.ToString("MMddyy", CultureInfo.InvariantCulture)}");
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
