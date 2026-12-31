using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System.Collections.Generic;
using System.Globalization;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks which files have space allocated in the sign's memory. The result is empty if there are none.
/// </summary>
public class ReadMemoryConfiguration : ISignRequest<IReadOnlyList<MemoryFile>>
{
	/// <summary>Label, type, lock, four digits for the size and four for the times</summary>
	private const int EntryLength = 11;

	private readonly Packet _packet = new Packet($"{CommandCodes.READ_SPECIAL}$");

	/// <inheritdoc />
	public IReadOnlyList<MemoryFile> ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_SPECIAL}$");
		if (data.Length % EntryLength != 0)
		{
			throw new NogginSignReplyException($"The sign's memory configuration has the wrong length. {Reply.Describe(reply)}");
		}

		var files = new List<MemoryFile>();
		for (var i = 0; i < data.Length; i += EntryLength)
		{
			var lockCode = data.Substring(i + 2, 1);
			if ((lockCode != CommandCodes.LOCKED && lockCode != CommandCodes.UNLOCKED)
				|| !int.TryParse(data.Substring(i + 3, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var size))
			{
				throw new NogginSignReplyException($"The sign's memory configuration has an entry that is not valid: {data.Substring(i, EntryLength)}");
			}

			files.Add(new MemoryFile(
				data.Substring(i, 1), data.Substring(i + 1, 1), lockCode == CommandCodes.LOCKED, size, data.Substring(i + 7, 4)));
		}

		return files;
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
