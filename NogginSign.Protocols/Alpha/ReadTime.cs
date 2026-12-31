using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Globalization;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the time on the sign's clock, as the hours and minutes since midnight.
/// </summary>
/// <remarks>
/// A TeleCaster takes up to about a second and a half to report a new time after <see cref="SetTime"/>.
/// </remarks>
public class ReadTime : ISignRequest<TimeSpan>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL} ");

	/// <inheritdoc />
	public TimeSpan ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL} ");
		if (!TimeSpan.TryParseExact(data, "hhmm", CultureInfo.InvariantCulture, out var time))
		{
			throw new NogginSignReplyException($"The sign's reply is not a time: {data}");
		}

		return time;
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
