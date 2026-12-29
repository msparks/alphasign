using System;

namespace NogginSign
{
	/// <summary>
	/// A text or string that is stored in the sign's memory.
	/// All files except text A must be allocated with <see cref="AllocateMemory"/> before they are written.
	/// </summary>
	public abstract class SignFile : ISignCommand
	{
		/// <param name="label">The label of the file on the sign</param>
		/// <param name="data">What the file contains</param>
		/// <param name="size">The size asked for, or null to use the default size and grow it to fit the data</param>
		/// <param name="defaultSize">The size to use if none is asked for</param>
		/// <param name="maxSize">The largest size this type of file can have</param>
		internal SignFile(string label, string data, int? size, int defaultSize, int maxSize)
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

			Label = label;
			Size = size ?? Math.Max(defaultSize, length);
		}

		/// <summary>
		/// The label of the file on the sign
		/// </summary>
		public string Label { get; }

		/// <summary>
		/// How many bytes to allocate for this on the sign. Each control code character counts as one byte.
		/// </summary>
		public int Size { get; }

		/// <summary>
		/// Describes this file in the sign's memory table: label, type, lock, size and a suffix
		/// </summary>
		internal abstract string ToAllocation();
	}
}
