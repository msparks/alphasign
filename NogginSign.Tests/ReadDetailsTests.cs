using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace NogginSign.Tests;

public class ReadDetailsTests
{
	// What a TeleCaster sent, with its checksums
	private const string NoDimensionsReply = "\u0001000\u0002E\u007F *** NOT SUPPORTED *** \u0003061C\u0004";
	private const string NoVersionsReply = "\u0001000\u0002Ev *** NOT SUPPORTED *** \u00030613\u0004";

	[Fact]
	public void Requests()
	{
		Assert.Equal("_01Z00_02F\"_04", new ReadSignInfo().ToString());
		Assert.Equal("_01Z00_02F#_04", new ReadMemoryPool().ToString());
		Assert.Equal("_01Z00_02F*_04", new ReadSerialErrors().ToString());
		Assert.Equal("_01Z00_02FU1_04", new ReadDimensions().ToString());
		Assert.Equal("_01Z00_02Fv_04", new ReadFirmwareVersions().ToString());
		Assert.Equal("_01Z00_02F-_04", new ReadSignIdentity().ToString());
	}

	[Fact]
	public void Read_info_from_a_TeleCaster()
	{
		var info = new ReadSignInfo().ParseReply(Bytes("\u0001000\u0002E\"XDF 4.31A04151327M00FFFF,0000\u000306BD\u0004"));

		Assert.Equal("XDF 4.31", info.Firmware);
		Assert.Equal("A", info.FirmwareRevision);
		Assert.Equal("0415", info.FirmwareDate);
		Assert.Equal(new TimeSpan(13, 27, 0), info.Time);
		Assert.Equal(TimeFormat.TwentyFourHour, info.TimeFormat);
		Assert.True(info.SpeakerEnabled);
		Assert.Equal((65535, 0), (info.Memory.Total, info.Memory.Free));
	}

	[Fact]
	public void Read_info_as_the_manual_describes_it()
	{
		var info = new ReadSignInfo().ParseReply(CreateReply("E\"\0EZ95    b01930905SFF8000,1F40"));

		Assert.Equal(("EZ95", "b", "0193"), (info.Firmware, info.FirmwareRevision, info.FirmwareDate));
		Assert.Equal(TimeFormat.TwelveHour, info.TimeFormat);
		Assert.False(info.SpeakerEnabled);
		Assert.Equal((32768, 8000), (info.Memory.Total, info.Memory.Free));
	}

	[Fact]
	public void Read_memory_pool_from_a_TeleCaster()
	{
		var memory = new ReadMemoryPool().ParseReply(Bytes("\u0001000\u0002E#FFFF,0000\u00030271\u0004"));

		Assert.Equal((65535, 0), (memory.Total, memory.Free));
	}

	[Theory]
	[InlineData("@", SerialErrors.None)] // From a TeleCaster
	[InlineData("`", SerialErrors.IllegalCommand)] // From a TeleCaster
	[InlineData("A", SerialErrors.Parity)]
	[InlineData("R", SerialErrors.Checksum | SerialErrors.Framing)]
	public void Read_serial_errors(string status, SerialErrors expected)
	{
		Assert.Equal(expected, new ReadSerialErrors().ParseReply(CreateReply($"E*{status}")));
	}

	[Fact]
	public void Read_dimensions()
	{
		var dimensions = new ReadDimensions().ParseReply(CreateReply("EU100F00010"));

		Assert.Equal((240, 16), (dimensions.Columns, dimensions.Rows));
	}

	[Fact]
	public void Read_firmware_versions()
	{
		var versions = new ReadFirmwareVersions().ParseReply(CreateReply("Ev11805001A,11805007a, 0102D02,0202A02"));

		Assert.Equal(new[] { "11805001A", "11805007a", "0102D02", "0202A02" }, versions);
	}

	[Fact]
	public void Details_the_sign_does_not_support_are_null()
	{
		Assert.Null(new ReadDimensions().ParseReply(Bytes(NoDimensionsReply)));
		Assert.Null(new ReadFirmwareVersions().ParseReply(Bytes(NoVersionsReply)));
	}

	[Fact]
	public void Other_requests_the_sign_does_not_support_throw()
	{
		var ex = Assert.Throws<NogginSignReplyException>(() => new ReadMemoryPool().ParseReply(CreateReply("E# *** NOT SUPPORTED *** ")));

		Assert.Contains("does not support", ex.Message);
	}

	[Fact]
	public void A_text_that_says_not_supported_can_be_read()
	{
		Assert.Equal(" *** NOT SUPPORTED *** ", new ReadText().ParseReply(CreateReply("AA *** NOT SUPPORTED *** ")).Text);
	}

	[Fact]
	public void Read_identity()
	{
		var identity = new ReadSignIdentity().ParseReply(CreateReply("E-b0F`"));

		Assert.Equal(("b", 15, SerialErrors.IllegalCommand), (identity.TypeCode, identity.Address, identity.Errors));
	}

	[Fact]
	public void Reply_timeout_allows_for_the_address()
	{
		ISignRequest<DayOfWeek> usual = new ReadDayOfWeek();

		Assert.Equal(TimeSpan.FromSeconds(3), usual.ReplyTimeout);
		Assert.Equal(TimeSpan.FromSeconds(3), new ReadSignIdentity().ReplyTimeout);
		Assert.Equal(TimeSpan.FromSeconds(10.5), new ReadSignIdentity(15).ReplyTimeout);
		Assert.Throws<ArgumentOutOfRangeException>(() => new ReadSignIdentity(256));
		Assert.Throws<ArgumentOutOfRangeException>(() => new ReadSignIdentity(-1));
	}

	[Fact]
	public void Details_that_are_not_valid_throw()
	{
		AssertThrows(new ReadSignInfo(), "E\"XDF 4.31A04152500M00FFFF,0000");
		AssertThrows(new ReadSignInfo(), "E\"XDF 4.31A0415");
		AssertThrows(new ReadMemoryPool(), "E#FFFF");
		AssertThrows(new ReadSerialErrors(), "E*0");
		AssertThrows(new ReadSerialErrors(), "E*");
		AssertThrows(new ReadDimensions(), "EU10080");
		AssertThrows(new ReadSignIdentity(), "E-b0");
		AssertThrows(new ReadSignIdentity(), "E-bXX@");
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
