namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// What a file in the sign's memory contains
/// </summary>
public enum MemoryFileType
{
	/// <summary>A type we don't know. See <see cref="MemoryFile.TypeCode"/> for what the sign said.</summary>
	Unknown,

	Text,

	String,

	Picture
}
