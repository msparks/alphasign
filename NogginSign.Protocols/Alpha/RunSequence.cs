using NogginSign.Protocols.Alpha.Constants;
using System.Collections.Generic;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Which texts the sign shows, and in what order. Use <see cref="SetRunSequence"/> to change it.
/// </summary>
public class RunSequence
{
	internal RunSequence(RunOrder order, bool locked, IReadOnlyList<string> labels)
	{
		Order = order;
		Locked = locked;
		Labels = labels;
	}

	public RunOrder Order { get; }

	/// <summary>
	/// Is the sign's remote control stopped from changing this
	/// </summary>
	public bool Locked { get; }

	/// <summary>
	/// The labels of the texts, in order. The sign skips any that don't exist.
	/// </summary>
	public IReadOnlyList<string> Labels { get; }
}
