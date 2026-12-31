namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// The color of a pixel in a <see cref="SignPicture"/>. Each value is the digit used in the picture's rows.
/// A sign that supports fewer colors may show the nearest one it has.
/// </summary>
public enum PixelColor
{
	Red = 1,
	Green = 2,
	Amber = 3,
	DimRed = 4,
	DimGreen = 5,
	Brown = 6,
	Orange = 7,
	Yellow = 8
}
