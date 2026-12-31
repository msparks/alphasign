using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Globalization;
using System.Text;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Reads the packets that a sign sends back (see section 6.1.2 of the protocol)
/// </summary>
internal static class Reply
{
	public const byte EndOfTransmission = 0x04;

	private const byte StartOfText = 0x02;
	private const byte EndOfText = 0x03;
	private const int ChecksumLength = 4;

	/// <summary>What a sign sends instead of data when it doesn't have a special function</summary>
	private const string NotSupported = " *** NOT SUPPORTED *** ";

	/// <summary>One character for each byte, so no values are lost</summary>
	private static readonly Encoding Latin1 = Encoding.GetEncoding("ISO-8859-1");

	/// <summary>
	/// Checks a reply and returns its data, without the command code at the start
	/// </summary>
	/// <param name="reply">The bytes the sign sent back</param>
	/// <param name="commandCode">What the data should start with. This is the code for writing, such as E&amp; for the day of the week.</param>
	public static string GetData(byte[] reply, string commandCode)
	{
		return GetOptionalData(reply, commandCode)
			?? throw new NogginSignReplyException("The sign does not support this request");
	}

	/// <summary>
	/// Does the same as <see cref="GetData"/>, but returns null if the sign says it doesn't support the request
	/// </summary>
	public static string GetOptionalData(byte[] reply, string commandCode)
	{
		if (reply == null || reply.Length == 0)
		{
			throw new NogginSignReplyException("The sign did not reply");
		}

		// Anything before the start of text is skipped, as the number of nulls varies
		var start = Array.IndexOf(reply, StartOfText);
		var end = start < 0 ? -1 : Array.IndexOf(reply, EndOfText, start);
		var endOfChecksum = end + 1 + ChecksumLength;
		if (end < 0 || reply.Length <= endOfChecksum || reply[endOfChecksum] != EndOfTransmission)
		{
			throw new NogginSignReplyException($"The sign's reply is incomplete or not in the expected format. {Describe(reply)}");
		}

		var sum = 0;
		for (var i = start; i <= end; i++)
		{
			sum += reply[i];
		}
		var expected = (sum & 0xFFFF).ToString("X4", CultureInfo.InvariantCulture);
		var checksum = Latin1.GetString(reply, end + 1, ChecksumLength);
		if (!string.Equals(checksum, expected, StringComparison.OrdinalIgnoreCase))
		{
			throw new NogginSignReplyException($"The sign's reply has the wrong checksum. It should be {expected}. {Describe(reply)}");
		}

		var contents = Latin1.GetString(reply, start + 1, end - start - 1);

		// A TeleCaster doesn't always repeat the rest of the command code, so there is one character before this
		if (commandCode.StartsWith(CommandCodes.WRITE_SPECIAL, StringComparison.Ordinal)
			&& contents.StartsWith(CommandCodes.WRITE_SPECIAL, StringComparison.Ordinal)
			&& contents.Length <= commandCode.Length + NotSupported.Length
			&& contents.EndsWith(NotSupported, StringComparison.Ordinal))
		{
			return null;
		}

		if (!contents.StartsWith(commandCode, StringComparison.Ordinal))
		{
			throw new NogginSignReplyException($"The sign's reply is for a different request. It should start with {commandCode}. {Describe(reply)}");
		}

		return contents.Substring(commandCode.Length);
	}

	/// <summary>
	/// Describes the raw bytes for an error message
	/// </summary>
	public static string Describe(byte[] reply)
	{
		return $"Received: {BitConverter.ToString(reply)}";
	}
}
