using NogginSign.Constants;
using Xunit;

namespace NogginSign.Tests
{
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
        public void Codes_in_text_are_converted(string code, string expected)
        {
            var command = new SignText($"A {code}B", mode: Mode.NormalHold);

            Assert.Equal($"_01Z00_02AA_1B0bA {expected}B_04", command.ToString());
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
}
