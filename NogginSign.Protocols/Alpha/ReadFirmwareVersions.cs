using NogginSign.Protocols.Alpha.Constants;
using System.Collections.Generic;
using System.Linq;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the part numbers and versions of the sign's firmware and FPGAs, in the order the sign gives them.
/// The result is null if the sign says it can't report this. The manual says that only Alpha 3.0 signs can.
/// Use <see cref="ReadSignInfo"/> for the firmware of other signs.
/// </summary>
public class ReadFirmwareVersions : ISignRequest<IReadOnlyList<string>>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}v");

	/// <inheritdoc />
	public IReadOnlyList<string> ParseReply(byte[] reply)
	{
		var data = Reply.GetOptionalData(reply, $"{CommandCodes.WRITE_SPECIAL}v");
		return data?.Split(',').Select(version => version.Trim()).ToList();
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
