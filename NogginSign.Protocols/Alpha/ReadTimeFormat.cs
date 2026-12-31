using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks whether the sign shows times in 12-hour or 24-hour format.
/// </summary>
public class ReadTimeFormat : ISignRequest<TimeFormat>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}'");

	/// <inheritdoc />
	public TimeFormat ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}'");
		return data switch
		{
			"S" => TimeFormat.TwelveHour,
			"M" => TimeFormat.TwentyFourHour,
			_ => throw new NogginSignReplyException($"The sign's reply is not a time format: {data}"),
		};
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
