using System;
using System.Collections.Generic;

namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// Small drawings to use in a <see cref="SignPicture"/>, such as <c>new SignPicture(Emoji.HEART, label: "B")</c>.
/// They are 7 pixels high, to match normal text, and only use red, green and amber.
/// </summary>
public static class Emoji
{
	// Faces

	public static readonly IReadOnlyList<string> SMILE = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"3303033",
		"3333333",
		"3033303",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> LAUGH = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"3303033",
		"3333333",
		"3000003",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> WINK = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"3303003",
		"3333333",
		"3033303",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> COOL = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"0000000",
		"3003003",
		"3333333",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> HEART_EYES = Array.AsReadOnly(new[]
	{
		"0333330",
		"3113113",
		"3113113",
		"3333333",
		"3033303",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> NEUTRAL = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"3303033",
		"3333333",
		"3333333",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> SURPRISED = Array.AsReadOnly(new[]
	{
		"0333330",
		"3303033",
		"3303033",
		"3333333",
		"3300033",
		"3300033",
		"0333330"
	});

	public static readonly IReadOnlyList<string> SAD = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"3303033",
		"3333333",
		"3300033",
		"3033303",
		"0333330"
	});

	public static readonly IReadOnlyList<string> ANGRY = Array.AsReadOnly(new[]
	{
		"0111110",
		"1011101",
		"1101011",
		"1111111",
		"1100011",
		"1011101",
		"0111110"
	});

	public static readonly IReadOnlyList<string> SKULL = Array.AsReadOnly(new[]
	{
		"0333330",
		"3333333",
		"3003003",
		"3003003",
		"3330333",
		"0333330",
		"0303030"
	});

	public static readonly IReadOnlyList<string> GHOST = Array.AsReadOnly(new[]
	{
		"0033300",
		"0333330",
		"3303033",
		"3303033",
		"3333333",
		"3333333",
		"3030303"
	});

	public static readonly IReadOnlyList<string> ALIEN = Array.AsReadOnly(new[]
	{
		"0222220",
		"2222222",
		"2022202",
		"2002002",
		"2222222",
		"0222220",
		"0022200"
	});

	// Weather

	public static readonly IReadOnlyList<string> SUN = Array.AsReadOnly(new[]
	{
		"3003003",
		"0333330",
		"0333330",
		"3333333",
		"0333330",
		"0333330",
		"3003003"
	});

	public static readonly IReadOnlyList<string> MOON = Array.AsReadOnly(new[]
	{
		"0033300",
		"0333000",
		"3330000",
		"3330000",
		"3330000",
		"0333000",
		"0033300"
	});

	public static readonly IReadOnlyList<string> CLOUD = Array.AsReadOnly(new[]
	{
		"000000000",
		"000333000",
		"003333300",
		"033333330",
		"333333333",
		"333333333",
		"000000000"
	});

	public static readonly IReadOnlyList<string> RAIN = Array.AsReadOnly(new[]
	{
		"000333000",
		"033333330",
		"333333333",
		"333333333",
		"000000000",
		"020020020",
		"200200200"
	});

	public static readonly IReadOnlyList<string> LIGHTNING = Array.AsReadOnly(new[]
	{
		"0003330",
		"0033300",
		"0333000",
		"3333330",
		"0033300",
		"0033000",
		"0330000"
	});

	public static readonly IReadOnlyList<string> SNOWFLAKE = Array.AsReadOnly(new[]
	{
		"2002002",
		"0202020",
		"0022200",
		"2222222",
		"0022200",
		"0202020",
		"2002002"
	});

	public static readonly IReadOnlyList<string> UMBRELLA = Array.AsReadOnly(new[]
	{
		"0011100",
		"0111110",
		"1111111",
		"0003000",
		"0003000",
		"0303000",
		"0030000"
	});

	public static readonly IReadOnlyList<string> RAINBOW = Array.AsReadOnly(new[]
	{
		"001111100",
		"013333310",
		"132222231",
		"132000231",
		"132000231",
		"132000231",
		"000000000"
	});

	// Nature

	public static readonly IReadOnlyList<string> FIRE = Array.AsReadOnly(new[]
	{
		"0001000",
		"0011000",
		"0011010",
		"0111110",
		"1113111",
		"1133311",
		"0133310"
	});

	public static readonly IReadOnlyList<string> TREE = Array.AsReadOnly(new[]
	{
		"0002000",
		"0022200",
		"0222220",
		"0022200",
		"0222220",
		"2222222",
		"0003000"
	});

	public static readonly IReadOnlyList<string> FLOWER = Array.AsReadOnly(new[]
	{
		"0110110",
		"1113111",
		"0133310",
		"1113111",
		"0110110",
		"0002000",
		"0022000"
	});

	public static readonly IReadOnlyList<string> CAT = Array.AsReadOnly(new[]
	{
		"3000003",
		"3300033",
		"3333333",
		"3033303",
		"3333333",
		"3330333",
		"0333330"
	});

	public static readonly IReadOnlyList<string> FISH = Array.AsReadOnly(new[]
	{
		"000000000",
		"003333003",
		"033333033",
		"330333333",
		"033333033",
		"003333003",
		"000000000"
	});

	// Objects

	public static readonly IReadOnlyList<string> HOUSE = Array.AsReadOnly(new[]
	{
		"0001000",
		"0011100",
		"0111110",
		"1111111",
		"0333330",
		"0330330",
		"0330330"
	});

	public static readonly IReadOnlyList<string> CAR = Array.AsReadOnly(new[]
	{
		"000000000",
		"001111100",
		"010010010",
		"111111111",
		"111111111",
		"033000330",
		"000000000"
	});

	public static readonly IReadOnlyList<string> ROCKET = Array.AsReadOnly(new[]
	{
		"0003000",
		"0033300",
		"0032300",
		"0033300",
		"0333330",
		"3011103",
		"0001000"
	});

	public static readonly IReadOnlyList<string> COFFEE = Array.AsReadOnly(new[]
	{
		"0202000",
		"0020200",
		"3333300",
		"3333333",
		"3333303",
		"3333333",
		"0333000"
	});

	public static readonly IReadOnlyList<string> CAKE = Array.AsReadOnly(new[]
	{
		"0001000",
		"0002000",
		"0333330",
		"3333333",
		"1111111",
		"3333333",
		"3333333"
	});

	public static readonly IReadOnlyList<string> GIFT = Array.AsReadOnly(new[]
	{
		"0030300",
		"0003000",
		"1113111",
		"1113111",
		"3333333",
		"1113111",
		"1113111"
	});

	public static readonly IReadOnlyList<string> BELL = Array.AsReadOnly(new[]
	{
		"0003000",
		"0033300",
		"0333330",
		"0333330",
		"0333330",
		"3333333",
		"0003000"
	});

	public static readonly IReadOnlyList<string> TROPHY = Array.AsReadOnly(new[]
	{
		"3333333",
		"3033303",
		"0333330",
		"0033300",
		"0003000",
		"0003000",
		"0033300"
	});

	public static readonly IReadOnlyList<string> MUSICAL_NOTE = Array.AsReadOnly(new[]
	{
		"0022222",
		"0022222",
		"0020002",
		"0020002",
		"0220022",
		"2220222",
		"0200020"
	});

	// Symbols

	public static readonly IReadOnlyList<string> HEART = Array.AsReadOnly(new[]
	{
		"0110110",
		"1111111",
		"1111111",
		"1111111",
		"0111110",
		"0011100",
		"0001000"
	});

	public static readonly IReadOnlyList<string> STAR = Array.AsReadOnly(new[]
	{
		"0003000",
		"0003000",
		"3333333",
		"0333330",
		"0033300",
		"0330330",
		"0300030"
	});

	public static readonly IReadOnlyList<string> THUMBS_UP = Array.AsReadOnly(new[]
	{
		"0003300",
		"0003300",
		"0033000",
		"3333333",
		"3333330",
		"3333333",
		"3333330"
	});

	public static readonly IReadOnlyList<string> CHECK_MARK = Array.AsReadOnly(new[]
	{
		"0000000",
		"0000002",
		"0000022",
		"2000220",
		"2202200",
		"0222000",
		"0020000"
	});

	public static readonly IReadOnlyList<string> CROSS_MARK = Array.AsReadOnly(new[]
	{
		"1100011",
		"1110111",
		"0111110",
		"0011100",
		"0111110",
		"1110111",
		"1100011"
	});

	public static readonly IReadOnlyList<string> WARNING = Array.AsReadOnly(new[]
	{
		"0003000",
		"0033300",
		"0030300",
		"0330330",
		"0333330",
		"3330333",
		"3333333"
	});

	public static readonly IReadOnlyList<string> ARROW_UP = Array.AsReadOnly(new[]
	{
		"0002000",
		"0022200",
		"0202020",
		"2002002",
		"0002000",
		"0002000",
		"0002000"
	});

	public static readonly IReadOnlyList<string> ARROW_DOWN = Array.AsReadOnly(new[]
	{
		"0002000",
		"0002000",
		"0002000",
		"2002002",
		"0202020",
		"0022200",
		"0002000"
	});

	public static readonly IReadOnlyList<string> ARROW_LEFT = Array.AsReadOnly(new[]
	{
		"0002000",
		"0020000",
		"0200000",
		"2222222",
		"0200000",
		"0020000",
		"0002000"
	});

	public static readonly IReadOnlyList<string> ARROW_RIGHT = Array.AsReadOnly(new[]
	{
		"0002000",
		"0000200",
		"0000020",
		"2222222",
		"0000020",
		"0000200",
		"0002000"
	});
}
