using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks whether the sign's speaker is turned on.
/// </summary>
public class ReadSpeakerEnabled : ISignRequest<bool>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}!");

	/// <inheritdoc />
	public bool ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}!");
		return data switch
		{
			"00" => true,
			"FF" => false,
			_ => throw new NogginSignReplyException($"The sign's reply is not a speaker setting: {data}"),
		};
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
