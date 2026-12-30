using NogginSign.Protocols.Alpha.Constants;
using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Sets the day of the week on the sign's clock.
/// </summary>
public class SetDayOfWeek : ISignCommand
{
	private readonly Packet _packet;

	/// <param name="day">The day to set, such as DateTime.Today.DayOfWeek</param>
	public SetDayOfWeek(DayOfWeek day)
	{
		if (day < DayOfWeek.Sunday || day > DayOfWeek.Saturday)
		{
			throw new ArgumentOutOfRangeException(nameof(day), day, "Not a valid day of the week");
		}

		// The sign counts from 1 for Sunday, but .NET counts from 0
		_packet = new Packet($"{CommandCodes.WRITE_SPECIAL}&{(int)day + 1}");
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
