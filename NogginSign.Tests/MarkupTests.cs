using System;
using System.Linq;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using Xunit;

namespace NogginSign.Tests;

public class MarkupTests
{
	/// <summary>
	/// Uses green as the default color, which is sent as _1C2
	/// </summary>
	private static readonly SignMarkup Markup = new SignMarkup(Colors.GREEN);

	[Fact]
	public void Color_tag_works_in_a_text()
	{
		var text = new SignMarkup().Convert("Hello <color value=\"red\">world</color>");

		Assert.Equal("_01Z00_02AA_1B0bHello _1C1world_04", new SignText(text, mode: Mode.NormalHold).ToString());
	}

	[Theory]
	[InlineData("red", Colors.RED)]
	[InlineData("green", Colors.GREEN)]
	[InlineData("amber", Colors.AMBER)]
	[InlineData("dimred", Colors.DIM_RED)]
	[InlineData("dimgreen", Colors.DIM_GREEN)]
	[InlineData("brown", Colors.BROWN)]
	[InlineData("orange", Colors.ORANGE)]
	[InlineData("yellow", Colors.YELLOW)]
	[InlineData("rainbow1", Colors.RAINBOW_1)]
	[InlineData("rainbow2", Colors.RAINBOW_2)]
	[InlineData("mix", Colors.COLOR_MIX)]
	[InlineData("auto", Colors.AUTOCOLOR)]
	public void Named_colors_work_in_any_case(string name, string code)
	{
		Assert.Equal(code + "x", Markup.Convert($"<color value=\"{name}\">x</color>"));
		Assert.Equal(code + "x", Markup.Convert($"<COLOR VALUE=\"{name.ToUpperInvariant()}\">x</COLOR>"));
	}

	[Theory]
	[InlineData("<color value=\"FF0000\">x</color>", "_1CZFF0000x")]
	[InlineData("<color value=\"#ff8800\">x</color>", "_1CZff8800x")]
	[InlineData("<color value='red'>x</color>", "_1C1x")]
	[InlineData("<color  value = 'red' >x</color >", "_1C1x")]
	public void Values_can_be_written_in_different_ways(string text, string expected)
	{
		AssertConverts(expected, text);
	}

	[Theory]
	[InlineData("Hello <color value='red'>big</color> world", "Hello _1C1big_1C2 world")]
	[InlineData("<color value='red'>a<color value='amber'>b</color>c</color>", "_1C1a_1C3b_1C1c")]
	[InlineData("<color value='red'>a<color value='amber'>b</color>c</color>d", "_1C1a_1C3b_1C1c_1C2d")]
	public void Closing_a_tag_goes_back_to_the_color_before_it(string text, string expected)
	{
		AssertConverts(expected, text);
	}

	[Theory]
	[InlineData("<color value='red'>a</color><color value='amber'>b</color>", "_1C1a_1C3b")]
	[InlineData("<color value='red'>a<color value='red'>b</color>c</color>", "_1C1abc")]
	[InlineData("a<color value='red'></color>b", "ab")]
	[InlineData("<color value='red'></color>", "")]
	public void Codes_that_would_do_nothing_are_not_sent(string text, string expected)
	{
		AssertConverts(expected, text);
	}

	[Theory]
	[InlineData("<color value='red'>a\rb", "_1C1a_0D_1C2b")]
	[InlineData("<color value='red'>a\r\nb", "_1C1a_0D_0A_1C2b")]
	[InlineData("<color value='red'>a\fb", "_1C1a_0C_1C2b")]
	[InlineData("<color value='red'>a</color>\rb", "_1C1a_0D_1C2b")]
	[InlineData("a\rb", "a_0Db")]
	[InlineData("<color value='red'>a<color value='amber'>b\rc", "_1C1a_1C3b_0D_1C2c")]
	public void End_of_a_line_closes_tags(string text, string expected)
	{
		AssertConverts(expected, text);
	}

	[Theory]
	[InlineData("<color value='red'>a\rb</color>c", "_1C1a_0D_1C2bc")]
	[InlineData("<color value='red'>a\r<color value='amber'>b</color>c</color>d", "_1C1a_0D_1C3b_1C2cd")]
	[InlineData("<color value='purple'>a\rb</color>", "<color value='purple'>a_0Db</color>")]
	public void Closing_tag_on_a_later_line_is_still_matched(string text, string expected)
	{
		AssertConverts(expected, text);
	}

	[Theory]
	[InlineData("Hello")]
	[InlineData("")]
	[InlineData(null)]
	[InlineData("Tom & Jerry")]
	[InlineData("5 < 6 > 4")]
	[InlineData("<red>a</red>")]
	[InlineData("<colour value='red'>a</colour>")]
	[InlineData("<colorful>")]
	[InlineData("<color>a</color>")]
	[InlineData("<color value='purple'>a</color>")]
	[InlineData("<color value='FF00'>a</color>")]
	[InlineData("<color value=red>a</color>")]
	[InlineData("<color value='red'/>a")]
	[InlineData("<color value='red'")]
	[InlineData("a</color>b")]
	public void Text_that_is_not_recognised_is_unchanged(string text)
	{
		Assert.Equal(text, Markup.Convert(text));
	}

	[Fact]
	public void Closing_a_bad_tag_does_not_close_the_one_around_it()
	{
		AssertConverts(
			"_1C1a<color value='purple'>b</color>c_1C2d",
			"<color value='red'>a<color value='purple'>b</color>c</color>d");
	}

	[Theory]
	[InlineData("&lt;color value='red'&gt;", "<color value='red'>")]
	[InlineData("a &amp; b", "a & b")]
	[InlineData("&amp;lt;", "&lt;")]
	[InlineData("&pound;", "&pound;")]
	public void Escapes_are_shown_as_text(string text, string expected)
	{
		AssertConverts(expected, text);
	}

	[Fact]
	public void Color_does_not_carry_on_into_the_next_section()
	{
		var sections = Markup.ConvertSections(new[]
		{
			new TextSection("<color value='red'>Top", Position.TopLine, Mode.NormalHold),
			new TextSection("Bottom", Position.BottomLine, Mode.NormalFlash)
		});

		Assert.Equal("_01Z00_02A0_1B\"b_1C1Top_1B&c_1C2Bottom_04", SignText.FromSections(sections, priority: true).ToString());
	}

	[Fact]
	public void Sections_without_tags_are_unchanged()
	{
		var sections = Markup.ConvertSections(new[] { new TextSection("Top"), new TextSection(null), new TextSection("Bottom") });

		Assert.Equal(new[] { "Top", null, "Bottom" }, sections.Select(s => s.Text));
	}

	[Fact]
	public void Sections_are_needed()
	{
		Assert.Throws<ArgumentNullException>(() => Markup.ConvertSections(null));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("green")]
	[InlineData("\u001CZFF")]
	[InlineData("\u001CZ#FF8800")]
	public void Default_color_must_be_a_color_code(string color)
	{
		Assert.Throws<ArgumentException>(() => new SignMarkup(color));
	}

	[Fact]
	public void Default_color_can_be_rgb()
	{
		var markup = new SignMarkup(Colors.Rgb("FF8800"));

		Assert.Equal(Colors.RED + "a" + Colors.Rgb("FF8800") + "b", markup.Convert("<color value='red'>a</color>b"));
	}

	/// <summary>
	/// Compares with control codes written as an underscore and two hex digits, as they are sent
	/// </summary>
	private static void AssertConverts(string expected, string text)
	{
		var converted = string.Concat(Markup.Convert(text).Select(c => c < ' ' ? $"_{(int)c:X2}" : c.ToString()));
		Assert.Equal(expected, converted);
	}
}
