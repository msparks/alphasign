namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// Constants used in transmission packets
/// </summary>
public static class PacketConstants
{
    public const string SOH     = "\u0001";  // Start of Header
    public const string STX     = "\u0002";  // Start of TeXt (precedes a command code)
    public const string ETX     = "\u0003";  // End of TeXt
    public const string EOT     = "\u0004";  // End Of Transmission
    //public const string #ENQ    = "\x05"  # Enquiry
    //public const string #ACK    = "\x06"  # Acknowledge
    public const string BEL     = "\x07";  // Bell
    public const string BS      = "\x08";  // Backspace
    public const string HT      = "\x09";  // Horizontal tab
    public const string LF      = "\x0A";  // Line Feed
    // Differs from the Python library on purpose. It uses 0A, but the protocol manual says 0D.
    public const string NL      = "\x0D";  // New Line
    public const string VT      = "\x0B";  // Vertical Tab
    //public const string #FF     = "\x0C"  # Form Feed
    public const string NP      = "\x0C";  // New Page
    public const string CR      = "\x0D";  // Carriage Return
    public const string CALL_STRING = "\u0010";  // Show a STRING file, followed by its label
    public const string CALL_PICTURE = "\u0014";  // Show a SMALL DOTS PICTURE file, followed by its label
    public const string CAN     = "\x18";  // Cancel
    public const string SUB     = "\x1A";  // Substitute (select charset)
    public const string ESC     = "\x1B";  // Escape character

    public const string NEWLINE = NL;
    public const string NEWPAGE = NP;
}
