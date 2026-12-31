namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// How many colors a <see cref="SignPicture"/> can have.
/// A sign that supports fewer may change the picture's pixels to the nearest colors it has.
/// </summary>
public enum PictureColors
{
	Monochrome,

	/// <summary>Red, green and amber</summary>
	ThreeColor,

	EightColor
}
