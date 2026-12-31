using NogginSign.Protocols.Alpha.Constants;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Describes a file that has space allocated in the sign's memory. It doesn't include what the file contains.
/// </summary>
public class MemoryFile
{
	internal MemoryFile(string label, string typeCode, bool locked, int size, string times)
	{
		Label = label;
		TypeCode = typeCode;
		Locked = locked;
		Size = size;
		Times = times;
	}

	/// <summary>
	/// The label of the file on the sign. Use it with <see cref="ReadText"/> or <see cref="ReadString"/>.
	/// </summary>
	public string Label { get; }

	public MemoryFileType Type => TypeCode switch
	{
		"A" => MemoryFileType.Text,
		"B" => MemoryFileType.String,
		// The manual gives this as both "D" and 43H, which is C
		"C" => MemoryFileType.Picture,
		"D" => MemoryFileType.Picture,
		_ => MemoryFileType.Unknown,
	};

	/// <summary>
	/// The sign's own code for the type
	/// </summary>
	public string TypeCode { get; }

	/// <summary>
	/// Is the sign's remote control stopped from changing this
	/// </summary>
	public bool Locked { get; }

	/// <summary>
	/// The bytes allocated. For a text this includes its position and mode, so it is more than <see cref="SizedSignFile.Size"/>.
	/// For a picture this is the height x 256, plus the width, in pixels.
	/// </summary>
	public int Size { get; }

	/// <summary>
	/// The last four characters of the sign's description. For a text these are its start and stop times as
	/// two-digit hex codes, where a start of FF means always. For a picture this is its colours, and strings don't use it.
	/// </summary>
	public string Times { get; }
}
