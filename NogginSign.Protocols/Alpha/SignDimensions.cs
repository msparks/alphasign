namespace NogginSign.Protocols.Alpha;

/// <summary>
/// The size of a sign in dots
/// </summary>
public class SignDimensions
{
	internal SignDimensions(int columns, int rows)
	{
		Columns = columns;
		Rows = rows;
	}

	public int Columns { get; }

	public int Rows { get; }
}
