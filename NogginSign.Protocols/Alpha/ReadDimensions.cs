using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System.Globalization;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the size of the sign in dots. The result is null if the sign says it can't report this.
/// The manual says that only some AlphaEclipse and RoadStar signs can.
/// </summary>
public class ReadDimensions : ISignRequest<SignDimensions>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}U1");

	/// <inheritdoc />
	public SignDimensions ParseReply(byte[] reply)
	{
		var data = Reply.GetOptionalData(reply, $"{CommandCodes.WRITE_SPECIAL}U1");
		if (data == null)
		{
			return null;
		}

		if (!Regex.IsMatch(data, @"\A[0-9A-Fa-f]{8}\z"))
		{
			throw new NogginSignReplyException($"The sign's reply is not a size: {data}");
		}

		return new SignDimensions(ToInt(data.Substring(0, 4)), ToInt(data.Substring(4)));
	}

	public override string ToString()
	{
		return _packet.ToString();
	}

	private static int ToInt(string hex)
	{
		return int.Parse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
	}
}
