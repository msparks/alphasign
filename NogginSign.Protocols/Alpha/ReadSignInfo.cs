using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for the sign's firmware, clock, speaker and memory.
/// </summary>
public class ReadSignInfo : ISignRequest<SignInfo>
{
	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}\"");

	/// <inheritdoc />
	public SignInfo ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}\"");

		// The manual puts a null at the start, but a TeleCaster doesn't. It also gives the speaker as both 00 and OO.
		var match = Regex.Match(data, @"\A\0?(?<name>.{8})(?<revision>.)(?<date>[0-9]{4})(?<time>[0-9]{4})(?<format>[SM])(?<speaker>00|OO|FF)(?<memory>.{9})\z");
		if (!match.Success
			|| !TimeSpan.TryParseExact(match.Groups["time"].Value, "hhmm", CultureInfo.InvariantCulture, out var time))
		{
			throw new NogginSignReplyException($"The sign's information is not in the expected format: {data}");
		}

		return new SignInfo(
			match.Groups["name"].Value.Trim(),
			match.Groups["revision"].Value,
			match.Groups["date"].Value,
			time,
			match.Groups["format"].Value == "M" ? TimeFormat.TwentyFourHour : TimeFormat.TwelveHour,
			match.Groups["speaker"].Value != "FF",
			MemoryPool.Parse(match.Groups["memory"].Value));
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
