using NogginSign.Protocols.Alpha.Constants;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Resets the sign without clearing its memory.
/// </summary>
public class SoftReset : ISignCommand
{
	private readonly Packet _packet = new Packet($"{CommandCodes.WRITE_SPECIAL},");

	public override string ToString()
	{
		return _packet.ToString();
	}
}
