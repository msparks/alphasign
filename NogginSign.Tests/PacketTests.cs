using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using Xunit;

namespace NogginSign.Tests;

/// <summary>
/// Checks that control codes are sent in the printable 3-byte format, such as _1B for ESC
/// </summary>
public class PacketTests
{
    [Fact]
    public void Position_and_mode_are_converted()
    {
        var command = new SignText("HELLO", mode: Mode.NormalHold);

        Assert.Equal("_01Z00_02AA_1B0bHELLO_04", command.ToString());
    }

    [Theory]
    [InlineData(Colours.RED, "_1C1")]
    [InlineData(Charsets.WIDE_ON, "_1D01")]
    [InlineData(Charsets.FLASH_ON, "_071")]
    [InlineData(Speeds.SPEED_5, "_19")]
    [InlineData(Speeds.NO_HOLD, "_09")]
    [InlineData(Characters.HEART, "_08l")]
    [InlineData(Counters.COUNTER_1, "_08z")]
    [InlineData(Counters.COUNTER_5, "_08~")]
    [InlineData(PacketConstants.NEWLINE, "_0D")]
    public void Codes_in_text_are_converted(string code, string expected)
    {
        var command = new SignText($"A {code}B", mode: Mode.NormalHold);

        Assert.Equal($"_01Z00_02AA_1B0bA {expected}B_04", command.ToString());
    }

    [Theory]
    [InlineData("a_b", "a_5Fb")]
    [InlineData("_1B", "_5F1B")] // Not an escape character
    [InlineData("__", "_5F_5F")]
    public void Underscores_are_escaped(string text, string expected)
    {
        Assert.Equal($"_01Z00_02AA_1B0b{expected}_04", new SignText(text, mode: Mode.NormalHold).ToString());
        Assert.Equal($"_01Z00_02G1{expected}_04", new SignString(text).ToString());
    }

    [Fact]
    public void Underscores_are_kept_in_the_one_byte_format()
    {
        var packet = new Packet("Aa_1Bb\u001B").ToString();

        Assert.Equal("\0\0\0\0\0\u0001Z00\u0002Aa_1Bb\u001B\u0004", Packet.ToOneByteFormat(packet));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Priority_text_without_a_message_has_no_mode(string text)
    {
        var command = new SignText(text, priority: true);

        Assert.Equal("_01Z00_02A0_04", command.ToString());
    }
}
