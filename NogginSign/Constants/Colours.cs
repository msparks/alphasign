using NogginSign.Exceptions;
using System.Text.RegularExpressions;

namespace NogginSign.Constants
{
    public static class Colours
    {
        // Colours
        public const string RED       = "\u001C1";
        public const string GREEN     = "\u001C2";
        public const string AMBER     = "\u001C3";
        public const string DIM_RED   = "\u001C4";
        public const string DIM_GREEN = "\u001C5";
        public const string BROWN     = "\u001C6";
        public const string ORANGE    = "\u001C7";
        public const string YELLOW    = "\u001C8";
        public const string RAINBOW_1 = "\u001C9";
        public const string RAINBOW_2 = "\u001CA";
        public const string COLOR_MIX = "\u001CB";
        public const string AUTOCOLOR = "\u001CC";

        /// <summary>
        /// Create color constant for use in TEXT and STRING files.
        /// </summary>
        /// <param name="rgb">6-character hex string in form RRGGBB, with or without a leading #.</param>
        /// <exception cref="SignColourException">The colour is not in this form</exception>
        public static string Rgb(string rgb)
        {
            return $"\u001CZ{ParseRgb(rgb)}";
        }

        /// <summary>
        /// Create shadow color constant for use in TEXT and STRING files.
        /// </summary>
        /// <param name="rgb">6-character hex string in form RRGGBB, with or without a leading #.</param>
        /// <exception cref="SignColourException">The colour is not in this form</exception>
        public static string ShadowRgb(string rgb)
        {
            return $"\u001CY{ParseRgb(rgb)}";
        }

        /// <summary>
        /// Checks a colour and returns it without its leading #
        /// </summary>
        private static string ParseRgb(string rgb)
        {
            var match = Regex.Match(rgb ?? "", @"\A#?([0-9A-Fa-f]{6})\z");
            if (!match.Success)
            {
                throw new SignColourException($"'{rgb}' is not a valid colour. Use six hex digits, such as CC66FF.");
            }
            return match.Groups[1].Value;
        }
    }
}
