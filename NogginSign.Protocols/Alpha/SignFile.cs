namespace NogginSign.Protocols.Alpha;

/// <summary>
/// A text, string or picture that is stored in the sign's memory.
/// All files except text A must be allocated with <see cref="AllocateMemory"/> before they are written.
/// </summary>
public abstract class SignFile : ISignCommand
{
	/// <param name="label">The label of the file on the sign</param>
	internal SignFile(string label)
	{
		Label = label;
	}

	/// <summary>
	/// The label of the file on the sign
	/// </summary>
	public string Label { get; }

	/// <summary>
	/// Describes this file in the sign's memory table: label, type, lock, size and a suffix
	/// </summary>
	internal abstract string ToAllocation();
}
