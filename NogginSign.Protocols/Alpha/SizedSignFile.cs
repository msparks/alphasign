using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// A text or string, which has a size in bytes.
/// </summary>
public abstract class SizedSignFile : SignFile
{
	/// <param name="label">The label of the file on the sign</param>
	/// <param name="data">What the file contains</param>
	/// <param name="size">The size asked for, or null to use the default size and grow it to fit the data</param>
	/// <param name="defaultSize">The size to use if none is asked for</param>
	/// <param name="maxSize">The largest size this type of file can have</param>
	internal SizedSignFile(string label, string data, int? size, int defaultSize, int maxSize)
		: base(label)
	{
		var length = data?.Length ?? 0;
		if (length > maxSize)
		{
			throw new ArgumentException($"This is {length} characters long, but the most that will fit is {maxSize}", nameof(data));
		}

		if (size < 1 || size > maxSize)
		{
			throw new ArgumentOutOfRangeException(nameof(size), size, $"The size must be from 1 to {maxSize}");
		}

		if (length > size)
		{
			throw new ArgumentException($"This is {length} characters long, but its size is only {size}", nameof(data));
		}

		Size = size ?? Math.Max(defaultSize, length);
	}

	/// <summary>
	/// How many bytes of data this can hold on the sign. Each control code character counts as one byte.
	/// <see cref="AllocateMemory"/> also makes room for the position and mode of a text.
	/// </summary>
	public int Size { get; }
}
