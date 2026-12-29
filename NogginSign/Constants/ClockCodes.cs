using System;

namespace NogginSign.Constants
{
	/// <summary>
	/// Codes that show the sign's own clock. Put them in the text of a <see cref="SignText"/>.
	/// </summary>
	public static class ClockCodes
	{
		/// <summary>
		/// Shows the time, in the format set with <see cref="SetTimeFormat"/>
		/// </summary>
		public const string TIME = "\u0013";

		/// <summary>
		/// Shows the date, or the day of the week
		/// </summary>
		public static string Date(DateFormat format)
		{
			if (format < DateFormat.MonthDayYearSlashes || format > DateFormat.DayOfWeek)
			{
				throw new ArgumentOutOfRangeException(nameof(format), format, "Not a valid date format");
			}

			return $"\u000B{(int)format}";
		}
	}
}
