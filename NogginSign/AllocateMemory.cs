using NogginSign.Constants;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NogginSign
{
	/// <summary>
	/// Reserves space in the sign's memory for texts and strings.
	/// This replaces the whole memory table and erases all the messages stored on the sign,
	/// so allocate every file you need together, then send each of them.
	/// <see cref="Sign.Send"/> waits a second after this, as it does for <see cref="ClearMemory"/>.
	/// </summary>
	public class AllocateMemory : ISignCommand
	{
		private readonly Packet _packet;

		/// <param name="files">Every text and string the sign needs to store</param>
		public AllocateMemory(params SignFile[] files)
		{
			// With no files, this would be the command to clear the memory
			if (files == null || files.Length == 0)
			{
				throw new ArgumentException("Give at least one file to allocate", nameof(files));
			}

			var labels = new HashSet<string>();
			foreach (var file in files)
			{
				CheckLabel(file, nameof(files));
				if (!labels.Add(file.Label))
				{
					throw new ArgumentException($"More than one file has the label '{file.Label}'", nameof(files));
				}
			}

			_packet = new Packet($"{CommandCodes.WRITE_SPECIAL}${string.Concat(files.Select(f => f.ToAllocation()))}");
		}

		public override string ToString()
		{
			return _packet.ToString();
		}

		/// <summary>
		/// Checks that a file has a label the sign can use, as a wrong one would garble the rest of the command
		/// </summary>
		internal static void CheckLabel(SignFile file, string parameterName)
		{
			if (file == null)
			{
				throw new ArgumentException("A file is null", parameterName);
			}

			if (file is SignText text && text.Priority)
			{
				throw new ArgumentException("A priority message doesn't need to be allocated or put in the run sequence", parameterName);
			}

			if (file.Label == null || file.Label.Length != 1 || file.Label[0] <= ' ' || file.Label[0] > '~')
			{
				throw new ArgumentException($"The label '{file.Label}' is not a single printable character", parameterName);
			}

			if (file.Label == "0")
			{
				throw new ArgumentException("The label 0 is reserved for the priority message", parameterName);
			}
		}
	}
}
