using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the sign's type and address. This also resets its serial errors.
/// </summary>
/// <remarks>
/// This follows the manual, but hasn't worked on a real sign. A TeleCaster doesn't reply to it.
/// </remarks>
public class ReadSignIdentity : ISignRequest<SignIdentity>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}-");

	/// <param name="highestAddress">
	/// The highest address the sign could have, from 0 to 255. Signs wait half a second longer for each address,
	/// so this sets how long to wait for a reply.
	/// </param>
	public ReadSignIdentity(int highestAddress = 0)
	{
		if (highestAddress < 0 || highestAddress > 255)
		{
			throw new ArgumentOutOfRangeException(nameof(highestAddress), highestAddress, "An address must be from 0 to 255");
		}

		ReplyTimeout = TimeSpan.FromSeconds(3 + highestAddress * 0.5);
	}

	/// <inheritdoc />
	public TimeSpan ReplyTimeout { get; }

	/// <inheritdoc />
	public SignIdentity ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}-");
		if (!Regex.IsMatch(data, @"\A.[0-9A-Fa-f]{2}.\z"))
		{
			throw new NogginSignReplyException($"The sign's reply is not a type and address: {data}");
		}

		return new SignIdentity(
			data.Substring(0, 1),
			int.Parse(data.Substring(1, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture),
			ReadSerialErrors.Parse(data.Substring(3)));
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
