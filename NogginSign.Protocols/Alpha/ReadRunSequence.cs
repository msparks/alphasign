using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System.Linq;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks which texts the sign shows, and in what order.
/// </summary>
public class ReadRunSequence : ISignRequest<RunSequence>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}.");

	/// <inheritdoc />
	public RunSequence ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}.");
		RunOrder? order = data.FirstOrDefault() switch
		{
			'T' => RunOrder.ByTime,
			'S' => RunOrder.InOrder,
			'D' => RunOrder.ByTimeThenDelete,
			_ => null,
		};
		var lockCode = data.Length > 1 ? data.Substring(1, 1) : null;
		if (order == null || (lockCode != CommandCodes.LOCKED && lockCode != CommandCodes.UNLOCKED))
		{
			throw new NogginSignReplyException($"The sign's run sequence is not valid: {data}");
		}

		var labels = data.Skip(2).Select(label => label.ToString()).ToList();
		return new RunSequence(order.Value, lockCode == CommandCodes.LOCKED, labels);
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
