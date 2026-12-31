using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace NogginSign.Tests;

public class ReadFileTests
{
	[Fact]
	public void Requests()
	{
		Assert.Equal("_01Z00_02BA_04", new ReadText().ToString());
		Assert.Equal("_01Z00_02BC_04", new ReadText("C").ToString());
		Assert.Equal("_01Z00_02B0_04", new ReadText(priority: true).ToString());
		Assert.Equal("_01Z00_02H1_04", new ReadString().ToString());
		Assert.Equal("_01Z00_02H2_04", new ReadString("2").ToString());
	}

	[Fact]
	public void Read_text_example_from_the_manual()
	{
		var text = new ReadText("C").ParseReply(Bytes(new string('\0', 20) + "\u0001000\u0002ACFILE C\u0003020C\u0004"));

		Assert.Equal("C", text.Label);
		Assert.Equal("FILE C", text.Text);
		Assert.False(text.Priority);
	}

	[Fact]
	public void Read_string_example_from_the_manual()
	{
		var result = new ReadString("2").ParseReply(Bytes(new string('\0', 20) + "\u0001000\u0002G28,234,000\u00030237\u0004"));

		Assert.Equal("2", result.Label);
		Assert.Equal("8,234,000", result.Text);
	}

	[Fact]
	public void Every_position_and_mode_can_be_read_and_sent_back()
	{
		foreach (var position in Enum.GetValues<Position>())
		{
			foreach (var mode in Enum.GetValues<Mode>())
			{
				var sent = new SignText("Hello", "B", position, mode);
				var read = new ReadText("B").ParseReply(CreateReply($"AB\u001B{position.ToCode()}{mode.ToCode()}Hello"));

				Assert.Equal("Hello", read.Text);
				Assert.Equal(position, read.Position);
				Assert.Equal(mode.ToCode(), read.Mode.ToCode()); // Some modes share a code
				Assert.Equal(sent.ToString(), read.ToString());
			}
		}
	}

	[Fact]
	public void Sections_can_be_read_and_sent_back()
	{
		var sent = SignText.FromSections(new[]
		{
			new TextSection("Top", Position.TopLine, Mode.NormalHold),
			new TextSection("Bottom", Position.BottomLine, Mode.SpecialSnow)
		});

		var read = new ReadText().ParseReply(CreateReply("AA\u001B\"bTop\u001B&n2Bottom"));

		Assert.Equal(Position.TopLine, read.Position);
		Assert.Equal(Mode.NormalHold, read.Mode);
		Assert.Equal(sent.ToString(), read.ToString());
	}

	[Theory]
	[InlineData("A0\u001B0bHello", "Hello")]
	[InlineData("A0", "")] // No priority message
	public void Read_priority_text(string contents, string expected)
	{
		foreach (var request in new[] { new ReadText(priority: true), new ReadText("0") })
		{
			var text = request.ParseReply(CreateReply(contents));

			Assert.True(text.Priority);
			Assert.Equal(expected, text.Text);
		}
	}

	[Fact]
	public void Characters_that_are_not_ascii_are_kept()
	{
		Assert.Equal("20\u00B0", new ReadString().ParseReply(CreateReply("G120\u00B0")).Text);
	}

	[Theory]
	[InlineData("AA\u001B")]
	[InlineData("AA\u001B0")]
	[InlineData("AA\u001B0n")]
	[InlineData("AA\u001B0dHello")] // Not a mode in the manual
	[InlineData("AA\u001B9bHello")]
	public void Unknown_position_or_mode_throws(string contents)
	{
		var ex = Assert.Throws<NogginSignReplyException>(() => new ReadText().ParseReply(CreateReply(contents)));

		Assert.Contains("position or mode", ex.Message);
	}

	[Fact]
	public void Reply_for_another_label_throws()
	{
		Assert.Throws<NogginSignReplyException>(() => new ReadText("A").ParseReply(CreateReply("ABHello")));
		Assert.Throws<NogginSignReplyException>(() => new ReadString("1").ParseReply(CreateReply("G2Hello")));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("AB")]
	public void Label_must_be_one_character(string label)
	{
		Assert.Throws<ArgumentException>(() => new ReadText(label));
		Assert.Throws<ArgumentException>(() => new ReadString(label));
	}

	private static byte[] CreateReply(string contents)
	{
		var body = $"\u0002{contents}\u0003";
		return Bytes($"\u0001000{body}{Bytes(body).Sum(b => b):X4}\u0004");
	}

	private static byte[] Bytes(string value) => Encoding.Latin1.GetBytes(value);
}
