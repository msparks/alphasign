using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Converts tags in a message to the codes the sign uses, such as <c>&lt;color value="red"&gt;Hello&lt;/color&gt;</c>.
/// The result can be used in a <see cref="SignText"/>, <see cref="SignString"/> or <see cref="TextSection"/>.
/// <para>
/// The value is the name of a color or six hex digits. Tags can be nested. Closing a tag goes back to the color
/// around it, or to the default color. The end of a line also closes the tags that are open.
/// </para>
/// <para>
/// Anything that isn't recognized is left in the text. Use <c>&amp;lt;</c>, <c>&amp;gt;</c> and <c>&amp;amp;</c>
/// to show a tag as text.
/// </para>
/// </summary>
public class SignMarkup
{
	private static readonly Dictionary<string, string> NamedColors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["red"] = Colors.RED,
		["green"] = Colors.GREEN,
		["amber"] = Colors.AMBER,
		["dimred"] = Colors.DIM_RED,
		["dimgreen"] = Colors.DIM_GREEN,
		["brown"] = Colors.BROWN,
		["orange"] = Colors.ORANGE,
		["yellow"] = Colors.YELLOW,
		["rainbow1"] = Colors.RAINBOW_1,
		["rainbow2"] = Colors.RAINBOW_2,
		["mix"] = Colors.COLOR_MIX,
		["auto"] = Colors.AUTOCOLOR,
	};

	/// <summary>
	/// Everything that needs converting. Text between the matches is copied as it is.
	/// </summary>
	private static readonly Regex Tokens = new Regex(
		@"(?<open><color(?:\s[^<>]*)?(?<!/)>)|(?<close></color\s*>)|(?<escape>&(?:lt|gt|amp);)|(?<lineEnd>[\r\n\f])",
		RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private static readonly Regex ColorValue = new Regex(
		@"\A<color\s+value\s*=\s*(?:""(?<value>[^""]*)""|'(?<value>[^']*)')\s*>\z",
		RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private readonly string _defaultColor;

	/// <param name="defaultColor">
	/// The color to go back to after the outermost tag is closed, from <see cref="Colors"/>.
	/// It is not added to text before the first tag.
	/// </param>
	public SignMarkup(string defaultColor = Colors.AUTOCOLOR)
	{
		if (defaultColor == null || !(NamedColors.ContainsValue(defaultColor) || IsRgbCode(defaultColor)))
		{
			throw new ArgumentException($"Use a color from {nameof(Colors)}, such as {nameof(Colors)}.{nameof(Colors.GREEN)}", nameof(defaultColor));
		}

		_defaultColor = defaultColor;
	}

	/// <summary>
	/// Converts the tags in some text
	/// </summary>
	/// <param name="text">The text. Null stays null, as that clears a priority message.</param>
	public string Convert(string text)
	{
		string sentColor = null;
		return Convert(text, ref sentColor);
	}

	/// <summary>
	/// Converts the tags in sections that will be used together in <see cref="SignText.FromSections"/>.
	/// Use this instead of converting each one by itself, so that a color doesn't carry on into the next section.
	/// </summary>
	public IReadOnlyList<TextSection> ConvertSections(IEnumerable<TextSection> sections)
	{
		if (sections == null)
		{
			throw new ArgumentNullException(nameof(sections));
		}

		string sentColor = null;
		return sections
			.Select(s => new TextSection(Convert(s.Text, ref sentColor), s.Position, s.Mode))
			.ToList();
	}

	/// <param name="text">The text to convert</param>
	/// <param name="sentColor">The last color code sent, or null if there hasn't been one</param>
	private string Convert(string text, ref string sentColor)
	{
		if (text == null)
		{
			return null;
		}

		var result = new StringBuilder(text.Length);
		var tags = new Stack<ColorTag>();
		var position = 0;

		foreach (Match token in Tokens.Matches(text))
		{
			AppendText(result, text.Substring(position, token.Index - position), tags, ref sentColor);
			position = token.Index + token.Length;

			if (token.Groups["open"].Success)
			{
				var tag = new ColorTag(ParseColor(token.Value));
				if (!tag.IsValid)
				{
					AppendText(result, token.Value, tags, ref sentColor);
				}
				tags.Push(tag);
			}
			else if (token.Groups["close"].Success)
			{
				// Keep this with its opening tag, if that was left in the text or is missing
				if (tags.Count == 0 || !tags.Peek().IsValid)
				{
					AppendText(result, token.Value, tags, ref sentColor);
				}
				if (tags.Count > 0)
				{
					tags.Pop();
				}
			}
			else if (token.Groups["escape"].Success)
			{
				AppendText(result, Unescape(token.Value), tags, ref sentColor);
			}
			else
			{
				result.Append(token.Value);
				// These stay in the stack so that their closing tags are still recognized on a later line
				foreach (var tag in tags)
				{
					tag.HasEnded = true;
				}
			}
		}

		AppendText(result, text.Substring(position), tags, ref sentColor);
		return result.ToString();
	}

	/// <summary>
	/// Adds text, after a color code if the color has changed. Waiting until there is text avoids sending codes that do nothing.
	/// </summary>
	private void AppendText(StringBuilder result, string text, Stack<ColorTag> tags, ref string sentColor)
	{
		if (text.Length == 0)
		{
			return;
		}

		var color = tags.FirstOrDefault(t => t.IsValid && !t.HasEnded)?.Color;
		if (color == null && sentColor != null)
		{
			color = _defaultColor;
		}

		if (color != null && color != sentColor)
		{
			result.Append(color);
			sentColor = color;
		}

		result.Append(text);
	}

	/// <summary>
	/// The code for the color in an opening tag, or null if it isn't valid
	/// </summary>
	private static string ParseColor(string tag)
	{
		var match = ColorValue.Match(tag);
		if (!match.Success)
		{
			return null;
		}

		var value = match.Groups["value"].Value;
		if (NamedColors.TryGetValue(value, out var code))
		{
			return code;
		}
		return Colors.IsRgb(value) ? Colors.Rgb(value) : null;
	}

	private static bool IsRgbCode(string code)
	{
		var prefixLength = Colors.RGB_PREFIX.Length;
		return code.Length == prefixLength + 6
			&& code.StartsWith(Colors.RGB_PREFIX, StringComparison.Ordinal)
			&& Colors.IsRgb(code.Substring(prefixLength));
	}

	private static string Unescape(string escape)
	{
		return escape.ToUpperInvariant() switch
		{
			"&LT;" => "<",
			"&GT;" => ">",
			_ => "&",
		};
	}

	private sealed class ColorTag
	{
		public ColorTag(string color)
		{
			Color = color;
		}

		/// <summary>
		/// The code for this color, or null if the tag has a bad value and was left in the text
		/// </summary>
		public string Color { get; }

		public bool IsValid => Color != null;

		/// <summary>
		/// Has the end of a line already closed this
		/// </summary>
		public bool HasEnded { get; set; }
	}
}
