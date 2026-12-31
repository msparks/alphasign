using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace NogginSign.Tests;

public class ReadSettingsTests
{
	[Fact]
	public void Requests()
	{
		Assert.Equal("_01Z00_02F _04", new ReadTime().ToString());
		Assert.Equal("_01Z00_02F;_04", new ReadDate().ToString());
		Assert.Equal("_01Z00_02F'_04", new ReadTimeFormat().ToString());
		Assert.Equal("_01Z00_02F!_04", new ReadSpeakerEnabled().ToString());
	}

	[Fact]
	public void Read_replies_from_a_TeleCaster()
	{
		// The checksums are the ones the sign sent
		Assert.Equal(new TimeSpan(0, 3, 0), new ReadTime().ParseReply(Bytes("\u0001000\u0002E 0003\u0003012D\u0004")));
		Assert.Equal(TimeFormat.TwentyFourHour, new ReadTimeFormat().ParseReply(Bytes("\u0001000\u0002E'M\u000300BE\u0004")));
		Assert.True(new ReadSpeakerEnabled().ParseReply(Bytes("\u0001000\u0002E!00\u000300CB\u0004")));
		Assert.Equal(new DateTime(2026, 12, 31), new ReadDate().ParseReply(Bytes("\u0001000\u0002E;123126\u000301B4\u0004")));
	}

	[Fact]
	public void Date_that_was_never_set_is_null()
	{
		// From a TeleCaster
		Assert.Null(new ReadDate().ParseReply(Bytes("\u0001000\u0002E;0101XX\u000301F7\u0004")));
	}

	[Fact]
	public void Read_other_values()
	{
		Assert.Equal(new TimeSpan(23, 59, 0), new ReadTime().ParseReply(CreateReply("E 2359")));
		Assert.Equal(TimeFormat.TwelveHour, new ReadTimeFormat().ParseReply(CreateReply("E'S")));
		Assert.False(new ReadSpeakerEnabled().ParseReply(CreateReply("E!FF")));
		Assert.Equal(new DateTime(2099, 1, 2), new ReadDate().ParseReply(CreateReply("E;010299")));
	}

	[Theory]
	[InlineData("E 2400")]
	[InlineData("E 1260")]
	[InlineData("E 123")]
	[InlineData("E ")]
	public void Time_that_is_not_valid_throws(string contents) => AssertThrows(new ReadTime(), contents);

	[Theory]
	[InlineData("E;130126")]
	[InlineData("E;013226")]
	[InlineData("E;022926")]
	[InlineData("E;0101")]
	[InlineData("E;XXXXXX")]
	[InlineData("E;1231261")]
	public void Date_that_is_not_valid_throws(string contents) => AssertThrows(new ReadDate(), contents);

	[Fact]
	public void Other_settings_that_are_not_valid_throw()
	{
		AssertThrows(new ReadTimeFormat(), "E'X");
		AssertThrows(new ReadSpeakerEnabled(), "E!0");
	}

	private static void AssertThrows<T>(ISignRequest<T> request, string contents)
	{
		Assert.Throws<NogginSignReplyException>(() => { request.ParseReply(CreateReply(contents)); });
	}

	private static byte[] CreateReply(string contents)
	{
		var body = $"\u0002{contents}\u0003";
		return Bytes($"\u0001000{body}{body.Sum(c => c):X4}\u0004");
	}

	private static byte[] Bytes(string value) => Encoding.Latin1.GetBytes(value);
}
