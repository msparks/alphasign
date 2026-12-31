using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using System;
using Xunit;

namespace NogginSign.Tests;

public class CommandTests
{
	[Fact]
	public void Clear_memory()
	{
		Assert.Equal("_01Z00_02E$_04", new ClearMemory().ToString());
	}

	[Fact]
	public void Write_string()
	{
		Assert.Equal("_01Z00_02G6hello_04", new SignString("hello", "6").ToString());
	}

	[Fact]
	public void String_in_text()
	{
		var name = new SignString("Ann", "6");
		var text = new SignText($"Hi {name.InsertCode}!", mode: Mode.NormalHold);

		Assert.Equal("_01Z00_02AA_1B0bHi _106!_04", text.ToString());
	}

	[Fact]
	public void Allocate_memory()
	{
		var command = new AllocateMemory(new SignText("Hi"), new SignString("hello", "6"));

		Assert.Equal("_01Z00_02E$AAU0044FFFF6BL00200000_04", command.ToString());
	}

	[Fact]
	public void Allocate_memory_with_unusable_files_throws()
	{
		Assert.Throws<ArgumentException>(() => new AllocateMemory());
		Assert.Throws<ArgumentException>(() => new AllocateMemory(new SignText("Hi", "1"), new SignString("hello", "1")));
		Assert.Throws<ArgumentException>(() => new AllocateMemory(new SignText("Hi", priority: true)));
		Assert.Throws<ArgumentException>(() => new AllocateMemory(new SignString("hello", "0")));
		Assert.Throws<ArgumentException>(() => new AllocateMemory(new SignString("hello", "12")));
		Assert.Throws<ArgumentException>(() => new AllocateMemory(new SignFile[] { null }));
	}

	[Theory]
	[InlineData(false, "U")]
	[InlineData(true, "L")]
	public void Run_sequence(bool locked, string expected)
	{
		var command = new SetRunSequence(new[] { new SignText("Hi"), new SignText("Bye", "B") }, locked);

		Assert.Equal($"_01Z00_02E.T{expected}AB_04", command.ToString());
	}

	[Fact]
	public void Run_sequence_of_one_text()
	{
		Assert.Equal("_01Z00_02E.TUA_04", new SetRunSequence(new[] { new SignText("Hi") }).ToString());
	}

	[Fact]
	public void Run_sequence_without_texts_throws()
	{
		Assert.Throws<ArgumentException>(() => new SetRunSequence(Array.Empty<SignText>()));
	}

	[Theory]
	[InlineData(0, null, 64, 32)]
	[InlineData(64, null, 64, 64)]
	[InlineData(100, null, 100, 100)]
	[InlineData(10, 10, 10, 10)]
	[InlineData(125, null, 125, 125)]
	public void Sizes(int length, int? size, int expectedText, int expectedString)
	{
		var data = new string('x', length);

		Assert.Equal(expectedText, new SignText(data, size: size).Size);
		Assert.Equal(expectedString, new SignString(data, size: size).Size);
	}

	[Fact]
	public void Data_longer_than_its_size_throws()
	{
		Assert.Throws<ArgumentException>(() => new SignText("Hello", size: 4));
		Assert.Throws<ArgumentException>(() => new SignString("Hello", size: 4));
		Assert.Throws<ArgumentException>(() => new SignString(new string('x', 126)));
		Assert.Throws<ArgumentOutOfRangeException>(() => new SignString("", size: 0));
		Assert.Throws<ArgumentOutOfRangeException>(() => new SignString("", size: 126));
	}

	[Theory]
	[InlineData(100, Mode.NormalHold, "0068")]
	[InlineData(100, Mode.SpecialTwinkle, "0068")]
	[InlineData(0xFFFB, Mode.NormalHold, "FFFF")]
	public void Allocation_has_room_for_the_position_and_mode(int length, Mode mode, string expected)
	{
		var command = new AllocateMemory(new SignText(new string('x', length), mode: mode));

		Assert.Equal($"_01Z00_02E$AAU{expected}FFFF_04", command.ToString());
	}

	[Fact]
	public void Text_too_long_to_allocate_throws()
	{
		Assert.Throws<ArgumentException>(() => new SignText(new string('x', 0xFFFC)));
	}

	[Fact]
	public void Texts_can_be_longer_than_strings()
	{
		Assert.Equal(300, new SignText(new string('x', 300)).Size);
	}

	[Fact]
	public void Soft_reset()
	{
		Assert.Equal("_01Z00_02E,_04", new SoftReset().ToString());
	}

	[Fact]
	public void Beep_defaults()
	{
		Assert.Equal("_01Z00_02E(20010_04", new Beep().ToString());
	}

	[Theory]
	[InlineData(254, 1.5, 15, "FEFF")]
	[InlineData(10, 0.3, 2, "0A32")] // Python sends 0.3 seconds as 0.2
	[InlineData(0, 0.6, 0, "0060")]
	[InlineData(0, 0.7, 0, "0070")]
	public void Beep_settings(int frequency, double duration, int repeat, string expected)
	{
		var command = new Beep(frequency, duration, repeat);

		Assert.Equal($"_01Z00_02E(2{expected}_04", command.ToString());
	}

	[Theory]
	[InlineData(-1, 0.1, 0)]
	[InlineData(255, 0.1, 0)]
	[InlineData(0, 0, 0)]
	[InlineData(0, 1.6, 0)]
	[InlineData(0, double.NaN, 0)]
	[InlineData(0, 0.1, -1)]
	[InlineData(0, 0.1, 16)]
	public void Beep_settings_out_of_range_throw(int frequency, double duration, int repeat)
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => new Beep(frequency, duration, repeat));
	}
}
