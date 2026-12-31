using NogginSign.Protocols.Alpha.Constants;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// Container for data to be sent to a sign device.
/// Packet objects are created by other classes and should not usually be instantiated directly.
/// </summary>
internal class Packet
{
    public Packet(string contents)
    {
        _contents = contents;
    }

    private readonly string _contents;

    /// <summary>
    /// Sign Address (see protocol)
    /// </summary>
    public string Address = "00";

    /// <summary>
    /// Type code (see protocol)
    /// </summary>
    public string Type { get; set; } = "Z";

    /// <summary>
    /// The packet in the printable 3-byte format (see section 5.2.2 of the protocol)
    /// </summary>
    public override string ToString()
    {
        return ToThreeByteFormat($"{PacketConstants.SOH}{Type}{Address}{PacketConstants.STX}{_contents}{PacketConstants.EOT}");
    }

    /// <summary>
    /// Converts each control code to an underscore and its two digit hex value, so ESC becomes _1B.
    /// Underscores are converted too, because the sign would treat them as the start of a control code.
    /// </summary>
    private static string ToThreeByteFormat(string packet)
    {
        var result = new StringBuilder(packet.Length);
        foreach (var character in packet)
        {
            if (character < ' ' || character == '_')
            {
                result.Append('_').Append(((int)character).ToString("X2", CultureInfo.InvariantCulture));
            }
            else
            {
                result.Append(character);
            }
        }
        return result.ToString();
    }

    /// <summary>
    /// Converts a packet to the standard 1-byte format (see section 5.1 of the protocol), so _1B becomes ESC.
    /// The nulls at the start let the sign work out the baud rate.
    /// </summary>
    internal static string ToOneByteFormat(string packet)
    {
        var contents = Regex.Replace(packet, "_([01][0-9A-F]|5F)",
            match => ((char)int.Parse(match.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToString());
        return "\0".Repeat(5) + contents;
    }

}
