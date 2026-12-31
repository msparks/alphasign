using System.Collections.Generic;
using System.Linq;
using NogginSign.Protocols.Alpha;
using NogginSign.Protocols.Alpha.Constants;
using NogginSign.Protocols.Exceptions;
using Xunit;

namespace NogginSign.Tests;

/// <summary>
/// Checks the exact characters of each constant against the values in the original Python library,
/// or in the protocol manual where the Python library is wrong.
/// Expected values are in hex so that they don't depend on C# escape sequences.
/// </summary>
public class ConstantsTests
{
    private static readonly Dictionary<string, string> ExpectedColours = new Dictionary<string, string>
    {
        [nameof(Colours.RED)] = "1C 31",
        [nameof(Colours.GREEN)] = "1C 32",
        [nameof(Colours.AMBER)] = "1C 33",
        [nameof(Colours.DIM_RED)] = "1C 34",
        [nameof(Colours.DIM_GREEN)] = "1C 35",
        [nameof(Colours.BROWN)] = "1C 36",
        [nameof(Colours.ORANGE)] = "1C 37",
        [nameof(Colours.YELLOW)] = "1C 38",
        [nameof(Colours.RAINBOW_1)] = "1C 39",
        [nameof(Colours.RAINBOW_2)] = "1C 41",
        [nameof(Colours.COLOR_MIX)] = "1C 42",
        [nameof(Colours.AUTOCOLOR)] = "1C 43",
    };

    private static readonly Dictionary<string, string> ExpectedCharsets = new Dictionary<string, string>
    {
        [nameof(Charsets.FIVE_HIGH_STD)] = "1A 31",
        [nameof(Charsets.FIVE_STROKE)] = "1A 32",
        [nameof(Charsets.SEVEN_HIGH_STD)] = "1A 33",
        [nameof(Charsets.SEVEN_STROKE)] = "1A 34",
        [nameof(Charsets.SEVEN_HIGH_FANCY)] = "1A 35",
        [nameof(Charsets.TEN_HIGH_STD)] = "1A 36",
        [nameof(Charsets.SEVEN_SHADOW)] = "1A 37",
        [nameof(Charsets.FULL_HEIGHT_FANCY)] = "1A 38",
        [nameof(Charsets.FULL_HEIGHT_STD)] = "1A 39",
        [nameof(Charsets.SEVEN_SHADOW_FANCY)] = "1A 3A",
        [nameof(Charsets.FIVE_WIDE)] = "1A 3B",
        [nameof(Charsets.SEVEN_WIDE)] = "1A 3C",
        [nameof(Charsets.SEVEN_FANCY_WIDE)] = "1A 3D",
        [nameof(Charsets.WIDE_STROKE_FIVE)] = "1A 3E",
        [nameof(Charsets.FIVE_HIGH_CUST)] = "1A 57",
        [nameof(Charsets.SEVEN_HIGH_CUST)] = "1A 58",
        [nameof(Charsets.TEN_HIGH_CUST)] = "1A 59",
        [nameof(Charsets.FIFTEEN_HIGH_CUST)] = "1A 5A",
        [nameof(Charsets.WIDE_ON)] = "1D 30 31",
        [nameof(Charsets.WIDE_OFF)] = "1D 30 30",
        [nameof(Charsets.DOUBLE_WIDE_ON)] = "1D 31 31",
        [nameof(Charsets.DOUBLE_WIDE_OFF)] = "1D 31 30",
        [nameof(Charsets.DOUBLE_HIGH_ON)] = "1D 32 31",
        [nameof(Charsets.DOUBLE_HIGH_OFF)] = "1D 32 30",
        [nameof(Charsets.TRUE_DESCENDERS_ON)] = "1D 33 31",
        [nameof(Charsets.TRUE_DESCENDERS_OFF)] = "1D 33 30",
        [nameof(Charsets.FIXED_WIDTH_ON)] = "1D 34 31",
        [nameof(Charsets.FIXED_WIDTH_OFF)] = "1D 34 30",
        [nameof(Charsets.FANCY_ON)] = "1D 35 31",
        [nameof(Charsets.FANCY_OFF)] = "1D 35 30",
        [nameof(Charsets.AUXILIARY_PORT_ON)] = "1D 36 31",
        [nameof(Charsets.AUXILIARY_PORT_OFF)] = "1D 36 30",
        [nameof(Charsets.SHADOW_CHARACTERS_ON)] = "1D 37 31",
        [nameof(Charsets.SHADOW_CHARACTERS_OFF)] = "1D 37 30",
        [nameof(Charsets.FLASH_ON)] = "07 31",
        [nameof(Charsets.FLASH_OFF)] = "07 30",
        [nameof(Charsets.PROPORTIONAL)] = "1E 30",
        [nameof(Charsets.FIXED_WIDTH)] = "1E 31",
    };

    [Fact]
    public void Colours_match_python_library()
    {
        Assert.Equal(ExpectedColours, GetConstants(typeof(Colours)));
    }

    [Fact]
    public void Charsets_match_python_library()
    {
        Assert.Equal(ExpectedCharsets, GetConstants(typeof(Charsets)));
    }

    [Theory]
    [InlineData(Counters.COUNTER_1, "08 7A")]
    [InlineData(Counters.COUNTER_2, "08 7B")]
    [InlineData(Counters.COUNTER_3, "08 7C")]
    [InlineData(Counters.COUNTER_4, "08 7D")]
    [InlineData(Counters.COUNTER_5, "08 7E")]
    public void Counters_match_protocol_manual(string counter, string expected)
    {
        Assert.Equal(expected, ToHex(counter));
    }

    [Fact]
    public void Line_and_page_codes_have_the_expected_values()
    {
        Assert.Equal("0D", ToHex(PacketConstants.NL));
        Assert.Equal("0D", ToHex(PacketConstants.NEWLINE));
        Assert.Equal("0A", ToHex(PacketConstants.LF));
        Assert.Equal("0D", ToHex(PacketConstants.CR));
        Assert.Equal("0C", ToHex(PacketConstants.NEWPAGE));
    }

    [Fact]
    public void Rgb_colours_start_with_the_colour_control_code()
    {
        Assert.Equal("1C 5A 43 43 36 36 46 46", ToHex(Colours.Rgb("CC66FF")));
        Assert.Equal("1C 59 43 43 36 36 46 46", ToHex(Colours.ShadowRgb("CC66FF")));
    }

    [Theory]
    [InlineData("CC66FF")]
    [InlineData("cc66ff")]
    public void Rgb_colours_can_start_with_a_hash(string rgb)
    {
        Assert.Equal(Colours.Rgb(rgb), Colours.Rgb("#" + rgb));
        Assert.Equal(Colours.ShadowRgb(rgb), Colours.ShadowRgb("#" + rgb));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("#")]
    [InlineData("CC66F")]
    [InlineData("CC66FFF")]
    [InlineData("##CC66FF")]
    [InlineData("CC66FG")]
    [InlineData("CC66FF\n")]
    [InlineData(" CC66FF")]
    [InlineData("red")]
    public void Invalid_rgb_colours_are_rejected(string rgb)
    {
        Assert.Throws<SignColourException>(() => Colours.Rgb(rgb));
        Assert.Throws<SignColourException>(() => Colours.ShadowRgb(rgb));
    }

    private static Dictionary<string, string> GetConstants(System.Type type)
    {
        return type.GetFields()
            .Where(f => f.IsLiteral)
            .ToDictionary(f => f.Name, f => ToHex((string)f.GetRawConstantValue()));
    }

    private static string ToHex(string value)
    {
        return string.Join(" ", value.Select(c => ((int)c).ToString("X2")));
    }
}
