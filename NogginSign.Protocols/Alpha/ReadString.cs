using NogginSign.Protocols.Alpha.Constants;
using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for a string that is stored on the sign.
/// </summary>
/// <remarks>
/// The size of the result is not what the sign has allocated, because the reply doesn't include that.
/// </remarks>
public class ReadString : ISignRequest<SignString>
{
	private readonly string _label;
	private readonly Packet _packet;

	/// <param name="label">The label of the string on the sign</param>
	public ReadString(string label = "1")
	{
		if (label?.Length != 1)
		{
			throw new ArgumentException("A label must be one character", nameof(label));
		}

		_label = label;
		_packet = new Packet($"{CommandCodes.READ_STRING}{label}");
	}

	/// <inheritdoc />
	public SignString ParseReply(byte[] reply)
	{
		return new SignString(Reply.GetData(reply, $"{CommandCodes.WRITE_STRING}{_label}"), _label);
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
