using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;

namespace NogginSign.ExampleWinUI;

/// <summary>
/// A colour the sign can use, and roughly what it looks like on screen
/// </summary>
public class SignColour
{
	/// <param name="name">The name to show</param>
	/// <param name="code">The code that changes the sign to this colour</param>
	/// <param name="rgbs">The colour as 0xRRGGBB. More than one makes a gradient.</param>
	public SignColour(string name, string code, params uint[] rgbs)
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
