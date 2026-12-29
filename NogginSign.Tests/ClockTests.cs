using NogginSign.Constants;
using System;
using Xunit;

namespace NogginSign.Tests
{
	public class ClockTests
	{
		[Theory]
		[InlineData(2026, 12, 27, "122726")]
		[InlineData(2005, 1, 2, "010205")]
		public void Set_date(int year, int month, int day, string expected)
		{
			Assert.Equal($"_01Z00_02E;{expected}_04", new SetDate(new DateTime(year, month, day)).ToString());
		}

		[Theory]
		[InlineData(DayOfWeek.Sunday, "1")]
		[InlineData(DayOfWeek.Monday, "2")] // Python sends Monday as 1
		[InlineData(DayOfWeek.Saturday, "7")]
		public void Set_day_of_week(DayOfWeek day, string expected)
		{
			Assert.Equal($"_01Z00_02E&{expected}_04", new SetDayOfWeek(day).ToString());
		}

		[Theory]
		[InlineData(18, 30, "1830")]
		[InlineData(0, 5, "0005")]
		public void Set_time(int hour, int minute, string expected)
		{
			Assert.Equal($"_01Z00_02E {expected}_04", new SetTime(new DateTime(2026, 12, 27, hour, minute, 59)).ToString());
		}

		[Theory]
		[InlineData(TimeFormat.TwelveHour, "S")]
		[InlineData(TimeFormat.TwentyFourHour, "M")]
		public void Set_time_format(TimeFormat format, string expected)
		{
			Assert.Equal($"_01Z00_02E'{expected}_04", new SetTimeFormat(format).ToString());
		}

		[Theory]
		[InlineData(DateFormat.MonthDayYearSlashes, "_0B0")]
		[InlineData(DateFormat.DayMonthYearSlashes, "_0B1")]
		[InlineData(DateFormat.MonthName, "_0B8")]
		[InlineData(DateFormat.DayOfWeek, "_0B9")]
		public void Clock_in_text(DateFormat format, string expected)
		{
			var text = new SignText($"{ClockCodes.TIME} {ClockCodes.Date(format)}", mode: Mode.NormalHold);

			Assert.Equal($"_01Z00_02AA_1B0b_13 {expected}_04", text.ToString());
		}

		[Fact]
		public void Values_that_do_not_exist_throw()
		{
			Assert.Throws<ArgumentOutOfRangeException>(() => new SetDayOfWeek((DayOfWeek)7));
			Assert.Throws<ArgumentOutOfRangeException>(() => new SetTimeFormat((TimeFormat)2));
			Assert.Throws<ArgumentOutOfRangeException>(() => ClockCodes.Date((DateFormat)10));
		}
	}
}
