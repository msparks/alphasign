using Microsoft.UI.Xaml.Media;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using System.Collections.Generic;
using Windows.Foundation;
using Windows.UI;

namespace NogginSign.ExampleWinUI;

/// <summary>
/// A colour the sign can use, and roughly what it looks like on screen
/// </summary>
public class SignColor
{
	private static readonly uint[] Rainbow = { 0xFF3B30, 0xFFB000, 0xFFE600, 0x3CE04A };

	/// <summary>
	/// The sign chooses the colour, so preview it as plain white
	/// </summary>
	public static SignColor None { get; } = new SignColor("None", "", 0xF2F2F2);

	/// <summary>
	/// Sends the name of each colour in that colour, instead of the message
	/// </summary>
	public static SignColor All { get; } = new SignColor("All colours", "", Rainbow);

	public static IReadOnlyList<SignColor> Named { get; } = new[]
	{
		new SignColor("Red", Colors.RED, 0xFF3B30),
		new SignColor("Green", Colors.GREEN, 0x3CE04A),
		new SignColor("Amber", Colors.AMBER, 0xFFB000),
		new SignColor("Dim red", Colors.DIM_RED, 0xA82A22),
		new SignColor("Dim green", Colors.DIM_GREEN, 0x258A2E),
		new SignColor("Brown", Colors.BROWN, 0xA8682C),
		new SignColor("Orange", Colors.ORANGE, 0xFF7A1A),
		new SignColor("Yellow", Colors.YELLOW, 0xFFE600),
		new SignColor("Rainbow 1", Colors.RAINBOW_1, Rainbow),
		new SignColor("Rainbow 2", Colors.RAINBOW_2, Rainbow),
		new SignColor("Mix", Colors.COLOR_MIX, Rainbow),
		new SignColor("Auto", Colors.AUTOCOLOR, Rainbow),
	};

	/// <param name="name">The name to show</param>
	/// <param name="code">The code that changes the sign to this colour</param>
	/// <param name="rgbs">The colour as 0xRRGGBB. More than one makes a gradient.</param>
	public SignColor(string name, string code, params uint[] rgbs)
	{
		Name = name;
		Code = code;
		Brush = CreateBrush(rgbs);
	}

	public string Name { get; }

	public string Code { get; }

	public Brush Brush { get; }

	/// <summary>
	/// Screen readers and typing to search in a list use this
	/// </summary>
	public override string ToString()
	{
		return Name;
	}

	private static Brush CreateBrush(uint[] rgbs)
	{
		if (rgbs.Length == 1)
		{
			return new SolidColorBrush(ToColor(rgbs[0]));
		}

		var brush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
		for (var i = 0; i < rgbs.Length; i++)
		{
			brush.GradientStops.Add(new GradientStop
			{
				Color = ToColor(rgbs[i]),
				Offset = (double)i / (rgbs.Length - 1)
			});
		}
		return brush;
	}

	private static Color ToColor(uint rgb)
	{
		return Color.FromArgb(255, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
	}
}
