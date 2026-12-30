using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Sets which texts the sign shows, and in what order.
/// </summary>
public class SetRunSequence : ISignCommand
{
	private readonly Packet _packet;

	/// <param name="texts">The texts to show, in order</param>
	/// <param name="locked">Stop the sequence from being changed with the sign's remote control</param>
	public SetRunSequence(IEnumerable<SignText> texts, bool locked = false)
	{
		var sequence = texts?.ToList();
		if (sequence == null || sequence.Count == 0)
		{
			throw new ArgumentException("Give at least one text to show", nameof(texts));
		}

		foreach (var text in sequence)
		{
			AllocateMemory.CheckLabel(text, nameof(texts));
		}

		var lockCode = locked ? CommandCodes.LOCKED : CommandCodes.UNLOCKED;
		_packet = new Packet($"{CommandCodes.WRITE_SPECIAL}.T{lockCode}{string.Concat(sequence.Select(t => t.Label))}");
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
