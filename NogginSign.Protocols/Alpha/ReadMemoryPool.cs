using NogginSign.Protocols.Alpha.Constants;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks how much memory the sign has for files.
/// </summary>
public class ReadMemoryPool : ISignRequest<MemoryPool>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}#");

	/// <inheritdoc />
	public MemoryPool ParseReply(byte[] reply)
	{
		return MemoryPool.Parse(Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}#"));
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
