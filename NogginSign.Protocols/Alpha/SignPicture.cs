using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// A small picture that can be shown inside a <see cref="SignText"/>. The protocol calls this a SMALL DOTS PICTURE.
/// <para>
/// Each row is a string with one character for each pixel: 0 off, 1 red, 2 green, 3 amber, 4 dim red, 5 dim green,
/// 6 brown, 7 orange, 8 yellow. Not every sign supports every color.
/// </para>
/// </summary>
public class SignPicture : SignFile
{
	private const int MaxHeight = 31;
	private const int MaxWidth = 255;
	private const char Off = '0';

	private readonly string _allocation;
	private readonly PictureColors _colors;
	private readonly string _packetText;

	/// <param name="rows">The rows from top to bottom, up to 31. They must all be the same length, up to 255.</param>
	/// <param name="label">The label of the picture on the sign. It must be different from the labels of the texts and strings.</param>
	/// <param name="colors">How many colors to allocate memory for</param>
	public SignPicture(IEnumerable<string> rows, string label = "B", PictureColors colors = PictureColors.EightColor)
		: base(label)
	{
		var all = rows?.ToList();
		CheckRows(all);

		_colors = colors;
		Rows = all.AsReadOnly();
		Height = all.Count;
		Width = all[0].Length;

		var size = Height.ToString("X2", CultureInfo.InvariantCulture) + Width.ToString("X2", CultureInfo.InvariantCulture);
		_allocation = $"{Label}D{CommandCodes.UNLOCKED}{size}{colors.ToCode()}";

		var start = $"{CommandCodes.WRITE_SMALL_DOTS}{Label}{size}";
		var pixels = string.Concat(all.Select(row => row + PacketConstants.CR));
		_packetText = new Packet(start + pixels).ToString();
		// Without the rows, the packet is the same up to the end marker
		RowsIndex = new Packet(start).ToString().LastIndexOf("_04", StringComparison.Ordinal);
	}

	/// <summary>
	/// The rows of pixels, from top to bottom
	/// </summary>
	public IReadOnlyList<string> Rows { get; }

	/// <summary>
	/// The height in pixels
	/// </summary>
	public int Height { get; }

	/// <summary>
	/// The width in pixels
	/// </summary>
	public int Width { get; }

	/// <summary>
	/// Put this in the text of a <see cref="SignText"/> to show the picture there.
	/// The picture is shown at the height of the text's font, so put <see cref="Charsets.FULL_HEIGHT_STD"/>
	/// before this if the picture is taller than normal text.
	/// </summary>
	public string InsertCode => PacketConstants.CALL_PICTURE + Label;

	/// <summary>
	/// Where the first row starts in the packet. The sign needs a pause before this.
	/// </summary>
	internal int RowsIndex { get; }

	/// <summary>
	/// Makes a copy of this picture in another color, with the same label.
	/// </summary>
	/// <param name="color">The new color</param>
	/// <param name="keepAccents">
	/// True to change only the main color, which is the one with the most pixels, and keep accents such as red eyes on an
	/// amber face. Accents that are already the new color won't stand out. False to make every lit pixel the new color.
	/// </param>
	public SignPicture WithColor(PixelColor color, bool keepAccents = true)
	{
		if (!Enum.IsDefined(typeof(PixelColor), color))
		{
			throw new ArgumentException("Not a valid color", nameof(color));
		}

		var mainColor = Rows.SelectMany(row => row)
			.Where(pixel => pixel != Off)
			.GroupBy(pixel => pixel)
			.OrderByDescending(pixels => pixels.Count())
			.FirstOrDefault()?.Key;
		var newPixel = (char)(Off + (int)color);

		var rows = Rows.Select(row => string.Concat(row.Select(pixel =>
			pixel == Off || (keepAccents && pixel != mainColor) ? pixel : newPixel)));
		return new SignPicture(rows, Label, _colors);
	}

	public override string ToString()
	{
		return _packetText;
	}

	internal override string ToAllocation()
	{
		return _allocation;
	}

	private static void CheckRows(List<string> rows)
	{
		if (rows == null || rows.Count == 0 || string.IsNullOrEmpty(rows[0]))
		{
			throw new ArgumentException("The picture is empty", nameof(rows));
		}

		var width = rows[0].Length;
		if (rows.Count > MaxHeight || width > MaxWidth)
		{
			throw new ArgumentException($"The picture is {rows.Count} pixels high and {width} wide, but the most is {MaxHeight} high and {MaxWidth} wide", nameof(rows));
		}

		for (var y = 0; y < rows.Count; y++)
		{
			var row = rows[y];
			if (row?.Length != width)
			{
				throw new ArgumentException($"Row {y + 1} is {row?.Length ?? 0} pixels wide, but the first row is {width}", nameof(rows));
			}

			foreach (var pixel in row)
			{
				if (pixel < '0' || pixel > '8')
				{
					throw new ArgumentException($"Row {y + 1} has the color '{pixel}', but colors must be from 0 to 8", nameof(rows));
				}
			}
		}
	}
}
