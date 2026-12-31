using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using System.Linq;
using System.Text;
using Xunit;

namespace NogginSign.Tests;

public class ReadMemoryTests
{
	[Fact]
	public void Requests()
	{
		Assert.Equal("_01Z00_02F$_04", new ReadMemoryConfiguration().ToString());
		Assert.Equal("_01Z00_02F._04", new ReadRunSequence().ToString());
	}

	[Fact]
	public void Read_memory_configuration_from_a_TeleCaster()
	{
		var entries = string.Concat("ABCDEFGHIJK".Select(label => $"{label}AU4F43FFFE"));

		// The checksum is the one the sign sent
		var files = new ReadMemoryConfiguration().ParseReply(Encoding.Latin1.GetBytes($"\u0001000\u0002E${entries}\u00031F8A\u0004"));

		Assert.Equal("ABCDEFGHIJK", string.Concat(files.Select(f => f.Label)));
		Assert.All(files, file =>
		{
			Assert.Equal(MemoryFileType.Text, file.Type);
			Assert.False(file.Locked);
			Assert.Equal(20291, file.Size);
			Assert.Equal("FFFE", file.Times);
		});
	}

	[Fact]
	public void Read_what_AllocateMemory_sends()
	{
		var command = new AllocateMemory(new SignText("Hello", "B", size: 100), new SignString("20", "1", size: 10)).ToString();
		var contents = command.Replace("_01Z00_02", "").Replace("_04", "");

		var files = new ReadMemoryConfiguration().ParseReply(CreateReply(contents));

		Assert.Equal(new[] { ("B", MemoryFileType.Text, false, 104), ("1", MemoryFileType.String, true, 10) },
			files.Select(f => (f.Label, f.Type, f.Locked, f.Size)));
	}

	[Theory]
	[InlineData("C", MemoryFileType.Picture)]
	[InlineData("D", MemoryFileType.Picture)]
	[InlineData("x", MemoryFileType.Unknown)]
	public void Other_types_keep_their_code(string code, MemoryFileType expected)
	{
		var file = Assert.Single(new ReadMemoryConfiguration().ParseReply(CreateReply($"E$P{code}L07502000")));

		Assert.Equal(expected, file.Type);
		Assert.Equal(code, file.TypeCode);
	}

	[Fact]
	public void Empty_memory_has_no_files()
	{
		Assert.Empty(new ReadMemoryConfiguration().ParseReply(CreateReply("E$")));
	}

	[Theory]
	[InlineData("E$AAU0040FFF")]
	[InlineData("E$AAX0040FFFF")]
	[InlineData("E$AAU00G0FFFF")]
	public void Memory_configuration_that_is_not_valid_throws(string contents)
	{
		Assert.Throws<NogginSignReplyException>(() => new ReadMemoryConfiguration().ParseReply(CreateReply(contents)));
	}

	[Fact]
	public void Read_run_sequence_from_a_TeleCaster()
	{
		var sequence = new ReadRunSequence().ParseReply(Encoding.Latin1.GetBytes("\u0001000\u0002E.TUABCDEFGHIJK\u00030423\u0004"));

		Assert.Equal(RunOrder.ByTime, sequence.Order);
		Assert.False(sequence.Locked);
		Assert.Equal("ABCDEFGHIJK", string.Concat(sequence.Labels));
	}

	[Theory]
	[InlineData("E.SLBA", RunOrder.InOrder, true, "BA")]
	[InlineData("E.DUA", RunOrder.ByTimeThenDelete, false, "A")]
	[InlineData("E.TU", RunOrder.ByTime, false, "")]
	public void Read_run_sequence(string contents, RunOrder order, bool locked, string labels)
	{
		var sequence = new ReadRunSequence().ParseReply(CreateReply(contents));

		Assert.Equal(order, sequence.Order);
		Assert.Equal(locked, sequence.Locked);
		Assert.Equal(labels, string.Concat(sequence.Labels));
	}

	[Theory]
	[InlineData("E.")]
	[InlineData("E.T")]
	[InlineData("E.XUA")]
	[InlineData("E.TXA")]
	public void Run_sequence_that_is_not_valid_throws(string contents)
	{
		Assert.Throws<NogginSignReplyException>(() => new ReadRunSequence().ParseReply(CreateReply(contents)));
	}

	private static byte[] CreateReply(string contents)
	{
		var body = $"\u0002{contents}\u0003";
		return Encoding.Latin1.GetBytes($"\u0001000{body}{body.Sum(c => c):X4}\u0004");
	}
}
