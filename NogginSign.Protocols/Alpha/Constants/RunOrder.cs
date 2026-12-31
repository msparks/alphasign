namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// How the sign decides which texts in the run sequence to show
/// </summary>
public enum RunOrder
{
	/// <summary>Show each text only at the times it is allocated with</summary>
	ByTime,

	/// <summary>Show every text in order, whatever its times are</summary>
	InOrder,

	/// <summary>Show each text at its times, then delete it when it reaches its stop time</summary>
	ByTimeThenDelete
}
