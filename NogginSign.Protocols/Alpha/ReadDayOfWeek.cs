using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the day of the week on the sign's clock.
/// </summary>
public class ReadDayOfWeek : ISignRequest<DayOfWeek>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}&");

	/// <inheritdoc />
	public DayOfWeek ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}&");
		if (data.Length != 1 || data[0] < '1' || data[0] > '7')
		{
			throw new NogginSignReplyException($"The sign's reply is not a day of the week: {data}");
		}

		// The sign counts from 1 for Sunday, but .NET counts from 0
		return (DayOfWeek)(data[0] - '1');
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
