namespace NogginSign.Protocols.Alpha.Constants;

/// <summary>
/// Extended characters.
/// These can be inserted into STRING or TEXT files.
/// The manual says they only work on BetaBrite 1036, AlphaPremiere 9000 and AlphaEclipse signs.
/// Other signs may show nothing, so use a <see cref="SignPicture"/> instead.
/// </summary>
public static class Characters
{
    public const string UP_ARROW         = "\x08\x64";
    public const string DOWN_ARROW       = "\x08\x65";
    public const string LEFT_ARROW       = "\x08\x66";
    public const string RIGHT_ARROW      = "\x08\x67";
    public const string PACMAN           = "\x08\x68";
    public const string SAIL_BOAT        = "\x08\x69";
    public const string BALL             = "\x08\x6A";
    public const string TELEPHONE        = "\x08\x6B";
    public const string HEART            = "\x08\x6C";
    public const string CAR              = "\x08\x6D";
    public const string HANDICAP         = "\x08\x6E";
    public const string RHINO            = "\x08\x6F";
    public const string MUG              = "\x08\x70";
    public const string SATELLITE_DISH   = "\x08\x71";
    public const string COPYRIGHT_SYMBOL = "\x08\x72";
    public const string MALE_SYMBOL      = "\x08\x73";
    public const string FEMALE_SYMBOL    = "\x08\x74";
    public const string BOTTLE           = "\x08\x75";
    public const string DISKETTE         = "\x08\x76";
    public const string PRINTER          = "\x08\x77";
    public const string MUSICAL_NOTE     = "\x08\x78";
    public const string INFINITY_SYMBOL  = "\x08\x79";
}
