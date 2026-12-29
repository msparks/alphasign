using NogginSign.Constants;
using System;
using Xunit;

namespace NogginSign.Tests
{
	/// <summary>
	/// Checks messages made of several sections, each with its own position and mode
	/// </summary>
	public class SectionTests
	{
		[Fact]
		public void Two_lines_are_sent_in_one_message()
		{
			var command = SignText.FromSections(CreateLines("Top", "Bottom"), priority: true);

			// This packet has been checked on a real sign
			Assert.Equal("_01Z00_02A0_1B\"bTop_1B&bBottom_04", command.ToString());
		}

		// These packets have been checked on a real sign, which shows sections with the same position in turn
		[Fact]
		public void Sections_can_have_the_same_position()
		{
			var fill = SignText.FromSections(new[]
			{
				new TextSection("Hello", Position.Fill, Mode.NormalRollLeft),
				new TextSection("World", Position.Fill, Mode.NormalFlash)
			}, priority: true);
			var bottomLines = SignText.FromSections(new[]
			{
				new TextSection("Top", Position.TopLine, Mode.NormalHold),
				new TextSection("One", Position.BottomLine, Mode.NormalHold),
				new TextSection("Two", Position.BottomLine, Mode.NormalHold)
			}, priority: true);

			Assert.Equal("_01Z00_02A0_1B0gHello_1B0cWorld_04", fill.ToString());
			Assert.Equal("_01Z00_02A0_1B\"bTop_1B&bOne_1B&bTwo_04", bottomLines.ToString());
		}

		[Fact]
		public void Sections_have_their_own_modes()
		{
			var command = SignText.FromSections(new[]
			{
				new TextSection("A", Position.TopLine, Mode.NormalFlash),
				new TextSection("B", Position.BottomLine, Mode.SpecialSnow)
			}, label: "C");

			Assert.Equal("_01Z00_02AC_1B\"cA_1B&n2B_04", command.ToString());
		}

		[Fact]
		public void One_section_is_the_same_as_a_text()
		{
			var command = SignText.FromSections(new[] { new TextSection("Hi") });

			Assert.Equal(new SignText("Hi").ToString(), command.ToString());
		}

		[Theory]
		[InlineData("Top", "", "_1B\"bTop")]
		[InlineData(null, "Bottom", "_1B&bBottom")]
		[InlineData(null, "", "")]
		public void Sections_without_text_are_left_out(string top, string bottom, string expected)
		{
			var command = SignText.FromSections(CreateLines(top, bottom), priority: true);

			Assert.Equal($"_01Z00_02A0{expected}_04", command.ToString());
		}

		[Fact]
		public void Size_includes_the_codes_between_sections()
		{
			var lines = CreateLines(new string('x', 40), new string('y', 40));

			Assert.Equal(83, SignText.FromSections(lines).Size);
			Assert.Throws<ArgumentException>(() => SignText.FromSections(lines, size: 82));
		}

		[Fact]
		public void At_least_one_section_is_needed()
		{
			Assert.Throws<ArgumentException>(() => SignText.FromSections(null));
			Assert.Throws<ArgumentException>(() => SignText.FromSections(Array.Empty<TextSection>()));
		}

		private static TextSection[] CreateLines(string top, string bottom)
		{
			return new[]
			{
				new TextSection(top, Position.TopLine, Mode.NormalHold),
				new TextSection(bottom, Position.BottomLine, Mode.NormalHold)
			};
		}
	}
}
