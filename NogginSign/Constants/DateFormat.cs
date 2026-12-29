namespace NogginSign.Constants
{
	/// <summary>
	/// How to show the date in a message. The values are the ones the sign uses.
	/// </summary>
	public enum DateFormat
	{
		/// <summary>MM/DD/YY</summary>
		MonthDayYearSlashes = 0,

		/// <summary>DD/MM/YY</summary>
		DayMonthYearSlashes = 1,

		/// <summary>MM-DD-YY</summary>
		MonthDayYearDashes = 2,

		/// <summary>DD-MM-YY</summary>
		DayMonthYearDashes = 3,

		/// <summary>MM.DD.YY</summary>
		MonthDayYearDots = 4,

		/// <summary>DD.MM.YY</summary>
		DayMonthYearDots = 5,

		/// <summary>MM DD YY</summary>
		MonthDayYearSpaces = 6,

		/// <summary>DD MM YY</summary>
		DayMonthYearSpaces = 7,

		/// <summary>MMM.DD, YYYY</summary>
		MonthName = 8,

		/// <summary>The day of the week</summary>
		DayOfWeek = 9,
	}
}
