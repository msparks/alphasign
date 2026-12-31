using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the date on the sign's clock, which is null if it has never been set.
/// Use <see cref="ReadDayOfWeek"/> for the day of the week.
/// </summary>
/// <remarks>
/// A TeleCaster takes about half a second to report a new date after <see cref="SetDate"/>.
/// </remarks>
public class ReadDate : ISignRequest<DateTime?>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL};");

	/// <inheritdoc />
	public DateTime? ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL};");

		// A TeleCaster replies with 0101XX until its date is set
		if (Regex.IsMatch(data, @"\A[0-9]{4}XX\z"))
		{
			return null;
		}

		// The sign only gives two digits for the year
		if (data.Length != 6
			|| !DateTime.TryParseExact(data.Insert(4, "20"), "MMddyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
		{
			throw new NogginSignReplyException($"The sign's reply is not a date: {data}");
		}

		return date;
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
