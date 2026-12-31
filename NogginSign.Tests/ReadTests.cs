using NogginSign.Protocols;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Exceptions;
using System;
using System.Linq;
using System.Text;
using Xunit;

namespace NogginSign.Tests;

public class ReadTests
{
	private const string FridayReply = "\u0001000\u0002E&6\u000300A6\u0004";

	[Fact]
	public void Request_day_of_week()
	{
		Assert.Equal("_01Z00_02F&_04", new ReadDayOfWeek().ToString());
	}

	[Fact]
	public void Requests_can_be_converted_to_the_one_byte_format()
	{
		Assert.Equal("\0\0\0\0\0\u0001Z00\u0002F&\u0004", Packet.ToOneByteFormat(new ReadDayOfWeek().ToString()));
	}

	[Theory]
	[InlineData(0)]
	[InlineData(20)] // The manual's example
	public void Read_day_of_week(int nulls)
	{
		var sign = new FakeSign();
		sign.Replies.Enqueue(Bytes(new string('\0', nulls) + FridayReply));

		Assert.Equal(DayOfWeek.Friday, sign.Read(new ReadDayOfWeek()));
	}

	[Theory]
	[InlineData("\u0001000\u0002E&1\u000300A1\u0004", DayOfWeek.Sunday)]
	[InlineData("\u0001000\u0002E&7\u000300A7\u0004", DayOfWeek.Saturday)]
	public void Read_first_and_last_day(string reply, DayOfWeek expected)
	{
		Assert.Equal(expected, new ReadDayOfWeek().ParseReply(Bytes(reply)));
	}

	[Fact]
	public void Incomplete_reply_throws()
	{
		for (var length = 1; length < FridayReply.Length; length++)
		{
			var reply = Bytes(FridayReply.Substring(0, length));
			var ex = Assert.Throws<NogginSignReplyException>(() => new ReadDayOfWeek().ParseReply(reply));
			Assert.Contains("incomplete", ex.Message);
		}
	}

	[Theory]
	[InlineData("", "did not reply")]
	[InlineData("\u0001000\u0002E&6\u000300A7\u0004", "wrong checksum")]
	[InlineData("\u0001000\u0002E'6\u000300A7\u0004", "different request")]
	[InlineData("\u0001000\u0002E&8\u000300A8\u0004", "not a day of the week")]
	public void Bad_reply_throws(string reply, string expectedMessage)
	{
		var ex = Assert.Throws<NogginSignReplyException>(() => new ReadDayOfWeek().ParseReply(Bytes(reply)));

		Assert.Contains(expectedMessage, ex.Message);
	}

	[Fact]
	public void Fake_sign_returns_replies_in_order_then_throws()
	{
		var sign = new FakeSign();
		sign.Replies.Enqueue(Bytes(FridayReply));
		sign.Replies.Enqueue(Bytes("\u0001000\u0002E&1\u000300A1\u0004"));

		var days = Enumerable.Range(0, 2).Select(_ => sign.Read(new ReadDayOfWeek())).ToArray();

		Assert.Equal(new[] { DayOfWeek.Friday, DayOfWeek.Sunday }, days);
		Assert.Throws<NogginSignReplyException>(() => sign.Read(new ReadDayOfWeek()));
	}

	[Fact]
	public void Read_throws_when_not_connected()
	{
		using var sign = new Sign("COM_NONE");

		Assert.Throws<NogginSignConnectionException>(() => sign.Read(new ReadDayOfWeek()));
	}

	[Fact]
	public void Signs_that_only_send_do_not_need_a_read_method()
	{
		ISign sign = new SendOnlySign();

		Assert.Throws<NotSupportedException>(() => sign.Read(new ReadDayOfWeek()));
	}

	private static byte[] Bytes(string value) => Encoding.Latin1.GetBytes(value);

	/// <summary>An implementation from before ISign had a Read method</summary>
	private class SendOnlySign : ISign
	{
		public bool Connected => true;

		public void Connect() { }

		public string Send(ISignCommand command) => command.ToString();
	}
}
