using NogginSign.Protocols.Exceptions;
using System.Globalization;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// How much memory the sign has for files
/// </summary>
public class MemoryPool
{
	private MemoryPool(int total, int free)
	{
		Total = total;
		Free = free;
	}

	/// <summary>
	/// The total size in bytes. The sign can't report more than 65,535, so it may have more than this.
	/// </summary>
	public int Total { get; }

	/// <summary>
	/// The bytes that aren't allocated. The sign can't report more than 65,535 of these either.
	/// </summary>
	public int Free { get; }

	/// <summary>
	/// Reads two sizes of four hex digits, such as FFFF,0000
	/// </summary>
	internal static MemoryPool Parse(string data)
	{
		if (!Regex.IsMatch(data, @"\A[0-9A-Fa-f]{4},[0-9A-Fa-f]{4}\z"))
		{
			throw new NogginSignReplyException($"The sign's reply is not a memory size: {data}");
		}

		return new MemoryPool(ToInt(data.Substring(0, 4)), ToInt(data.Substring(5)));
	}

	private static int ToInt(string hex)
	{
		return int.Parse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
	}
}
