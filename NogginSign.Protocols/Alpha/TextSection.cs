using NogginSign.Protocols.Alpha.Constants;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Part of a message, with its own position and mode. Use these with <see cref="SignText.FromSections"/>.
/// </summary>
public class TextSection
{
	/// <param name="text">What this part says</param>
	/// <param name="position">Where to show it</param>
	/// <param name="mode">How to show it</param>
	public TextSection(string text, Position position = Position.Fill, Mode mode = Mode.NormalAutoMode)
	{
		Text = text;
		Position = position;
		Mode = mode;
	}

	public string Text { get; }

	public Position Position { get; }

	public Mode Mode { get; }
}
