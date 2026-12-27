namespace NogginSign.Constants
{
    /// <summary>
    /// 
    /// </summary>
    /// <example>
    /// msg = alphasign.Text("%sthis is wide" % alphasign.charsets.FIVE_WIDE, label="A")
    /// </example>
    public static class Charsets
    {
        // Character sets
        public const string FIVE_HIGH_STD         = "\u001A1";
        public const string FIVE_STROKE           = "\u001A2";
        public const string SEVEN_HIGH_STD        = "\u001A3";
        public const string SEVEN_STROKE          = "\u001A4";
        public const string SEVEN_HIGH_FANCY      = "\u001A5";
        public const string TEN_HIGH_STD          = "\u001A6";
        public const string SEVEN_SHADOW          = "\u001A7";
        public const string FULL_HEIGHT_FANCY     = "\u001A8";
        public const string FULL_HEIGHT_STD       = "\u001A9";
        public const string SEVEN_SHADOW_FANCY    = "\u001A:";
        public const string FIVE_WIDE             = "\u001A;";
        public const string SEVEN_WIDE            = "\u001A<";
        public const string SEVEN_FANCY_WIDE      = "\u001A=";
        public const string WIDE_STROKE_FIVE      = "\u001A>";

        // Alpha 2.0 and 3.0 only
        public const string FIVE_HIGH_CUST        = "\u001AW";
        public const string SEVEN_HIGH_CUST       = "\u001AX";
        public const string TEN_HIGH_CUST         = "\u001AY";
        public const string FIFTEEN_HIGH_CUST     = "\u001AZ";

        // Character attributes
        public const string WIDE_ON               = "\u001D01";
        public const string WIDE_OFF              = "\u001D00";
        public const string DOUBLE_WIDE_ON        = "\u001D11";
        public const string DOUBLE_WIDE_OFF       = "\u001D10";
        public const string DOUBLE_HIGH_ON        = "\u001D21";
        public const string DOUBLE_HIGH_OFF       = "\u001D20";
        public const string TRUE_DESCENDERS_ON    = "\u001D31";
        public const string TRUE_DESCENDERS_OFF   = "\u001D30";
        public const string FIXED_WIDTH_ON        = "\u001D41";
        public const string FIXED_WIDTH_OFF       = "\u001D40";
        public const string FANCY_ON              = "\u001D51";
        public const string FANCY_OFF             = "\u001D50";
        public const string AUXILIARY_PORT_ON     = "\u001D61";
        public const string AUXILIARY_PORT_OFF    = "\u001D60";
        public const string SHADOW_CHARACTERS_ON  = "\u001D71";
        public const string SHADOW_CHARACTERS_OFF = "\u001D70";

        public const string FLASH_ON              = "\u00071";
        public const string FLASH_OFF             = "\u00070";

        // Character spacing
        public const string PROPORTIONAL          = "\u001E0";
        public const string FIXED_WIDTH           = "\u001E1";
    }
}