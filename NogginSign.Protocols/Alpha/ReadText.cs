using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Asks for a text that is stored on the sign.
/// </summary>
/// <remarks>
/// If the text has several sections, <see cref="SignText.Position"/> and <see cref="SignText.Mode"/> are for the first one.
/// The codes for the others are left in <see cref="SignText.Text"/>, the same as with <see cref="SignText.FromSections"/>.
/// If the sign gives no position and mode, they are the defaults for <see cref="SignText"/>.
/// The size is not what the sign has allocated, because the reply doesn't include that.
/// </remarks>
public class ReadText : ISignRequest<SignText>
{
	private const string PriorityLabel = "0";

	private readonly string _label;
	private readonly Packet _packet;
	private readonly bool _priority;

	/// <param name="label">The label of the text on the sign. Not used for priority messages.</param>
	/// <param name="priority">Read the priority message, which is empty if there isn't one</param>
	public ReadText(string label = "A", bool priority = false)
	{
		_label = priority ? PriorityLabel : label;
		if (_label?.Length != 1)
		{
			throw new ArgumentException("A label must be one character", nameof(label));
		}

		_priority = _label == PriorityLabel;
		_packet = new Packet($"{CommandCodes.READ_TEXT}{_label}");
	}

	/// <inheritdoc />
	public SignText ParseReply(byte[] reply)
	{
		var data = Reply.GetData(reply, $"{CommandCodes.WRITE_TEXT}{_label}");
		if (!data.StartsWith(PacketConstants.ESC, StringComparison.Ordinal))
		{
			return new SignText(data, _label, priority: _priority);
		}

		// Escape, then a position, then a mode. Special modes have two characters and start with n.
		var modeLength = data.Length > 2 && data[2] == 'n' ? 2 : 1;
		var textStart = 2 + modeLength;
		if (data.Length < textStart
			|| !EnumConverterExtensions.TryGetPosition(data.Substring(1, 1), out var position)
			|| !EnumConverterExtensions.TryGetMode(data.Substring(2, modeLength), out var mode))
		{
			throw new NogginSignReplyException($"The text has a position or mode that is not supported. {Reply.Describe(reply)}");
		}

		return new SignText(data.Substring(textStart), _label, position, mode, _priority);
	}

	public override string ToString()
	{
		return _packet.ToString();
	}
}
