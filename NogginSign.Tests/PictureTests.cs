using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace NogginSign.Tests;

public class PictureTests
{
	private static readonly string[] Triangle = ["00200", "02020", "22222"];

	[Fact]
	public void Write_picture()
	{
		var picture = new SignPicture(["00200", "02020", "22222"]);

		Assert.Equal("_01Z00_02IB030500200_0D02020_0D22222_0D_04", picture.ToString());
		Assert.Equal(3, picture.Height);
		Assert.Equal(5, picture.Width);
	}

	[Fact]
	public void Sending_returns_the_whole_packet()
	{
		var picture = new SignPicture(Triangle);

		Assert.Equal(picture.ToString(), new FakeSign().Send(picture));
	}

	[Fact]
	public void Show_picture_in_a_text()
	{
		var picture = new SignPicture(Triangle);

		Assert.Equal("_01Z00_02AA_1B0b_14B_04", new SignText(picture.InsertCode, mode: Mode.NormalHold).ToString());
	}

	[Fact]
	public void Allocate_with_a_text_and_a_string()
	{
		var command = new AllocateMemory(new SignText("Hi"), new SignString("20"), new SignPicture(Triangle));

		Assert.Equal("_01Z00_02E$AAU0044FFFF1BL00200000BDU03054000_04", command.ToString());
	}

	[Theory]
	[InlineData(PictureColors.Monochrome, "1000")]
	[InlineData(PictureColors.ThreeColor, "2000")]
	[InlineData(PictureColors.EightColor, "4000")]
	public void Number_of_colors(PictureColors colors, string expected)
	{
		var command = new AllocateMemory(new SignPicture(Triangle, colors: colors));

		Assert.Equal($"_01Z00_02E$BDU0305{expected}_04", command.ToString());
	}

	[Theory]
	[InlineData("B", "_01Z00_02IB0305")]
	[InlineData("_", "_01Z00_02I_5F0305")]
	public void Pause_is_between_the_width_and_the_first_row(string label, string expectedStart)
	{
		var picture = new SignPicture(Triangle, label);

		Assert.Equal(expectedStart, picture.ToString().Substring(0, picture.RowsIndex));
	}

	[Fact]
	public void Emoji_match_the_height_of_normal_text()
	{
		var fields = typeof(Emoji).GetFields();

		Assert.NotEmpty(fields);
		Assert.All(fields, field =>
		{
			var picture = new SignPicture((IReadOnlyList<string>)field.GetValue(null));
			Assert.Equal(7, picture.Height);
			Assert.All(picture.Rows, row => Assert.Matches("^[0-3]+$", row));
		});
	}

	[Fact]
	public void Change_the_color()
	{
		var picture = new SignPicture(["00200", "02020", "22222"], "C", PictureColors.ThreeColor);

		var red = picture.WithColor(PixelColor.Red);

		Assert.Equal(["00100", "01010", "11111"], red.Rows);
		Assert.Equal("C", red.Label);
		Assert.Equal("_01Z00_02E$CDU03052000_04", new AllocateMemory(red).ToString());
		Assert.Equal(["00200", "02020", "22222"], picture.Rows);
	}

	[Fact]
	public void Changing_the_color_can_keep_or_change_the_accents()
	{
		var face = new SignPicture(["333", "131", "303"]);

		Assert.Equal(["888", "181", "808"], face.WithColor(PixelColor.Yellow).Rows);
		Assert.Equal(["888", "888", "808"], face.WithColor(PixelColor.Yellow, keepAccents: false).Rows);
	}

	[Fact]
	public void Changing_the_color_of_a_blank_picture_does_nothing()
	{
		Assert.Equal(["000"], new SignPicture(["000"]).WithColor(PixelColor.Red).Rows);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(9)]
	public void Changing_to_an_unknown_color_throws(int color)
	{
		Assert.Throws<ArgumentException>(() => new SignPicture(Triangle).WithColor((PixelColor)color));
	}

	[Fact]
	public void Largest_picture()
	{
		var picture = new SignPicture(Enumerable.Repeat(new string('8', 255), 31));

		Assert.StartsWith("_01Z00_02IB1FFF888", picture.ToString());
	}

	[Theory]
	[InlineData(32, 1)]
	[InlineData(1, 256)]
	[InlineData(0, 0)]
	[InlineData(1, 0)]
	public void Wrong_size_throws(int height, int width)
	{
		Assert.Throws<ArgumentException>(() => new SignPicture(Enumerable.Repeat(new string('1', width), height)));
	}

	[Fact]
	public void Missing_rows_throw()
	{
		Assert.Throws<ArgumentException>(() => new SignPicture(null));
		Assert.Throws<ArgumentException>(() => new SignPicture(["111", null]));
	}

	[Fact]
	public void Rows_of_different_lengths_throw()
	{
		var exception = Assert.Throws<ArgumentException>(() => new SignPicture(["111", "11"]));

		Assert.Contains("Row 2 is 2 pixels wide", exception.Message);
	}

	[Theory]
	[InlineData("9")]
	[InlineData("A")]
	[InlineData(" ")]
	[InlineData("_")]
	public void Unknown_color_throws(string pixel)
	{
		var exception = Assert.Throws<ArgumentException>(() => new SignPicture(["111", $"1{pixel}1"]));

		Assert.Contains($"Row 2 has the color '{pixel}'", exception.Message);
	}
}
