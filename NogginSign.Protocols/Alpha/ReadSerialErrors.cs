using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks what problems the sign has had with what it received. This also resets them.
/// </summary>
public class ReadSerialErrors : ISignRequest<SerialErrors>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}*");

	/// <inheritdoc />
	public SerialErrors ParseReply(byte[] reply)
	{
		return Parse(Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}*"));
	}

	/// <summary>
	/// Reads the status character. Its top two bits are always 01, and each of the others is an error.
	/// </summary>
	internal static SerialErrors Parse(string data)
	{
		if (data.Length != 1 || (data[0] & 0xC0) != 0x40)
		{
			throw new NogginSignReplyException($"The sign's reply is not an error status: {data}");
		}

		return (SerialErrors)(data[0] & 0x3F);
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
