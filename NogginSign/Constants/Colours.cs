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
        /// <param name="rgb">6-character hex string in form RRGGBB.</param>
        public static string Rgb(string rgb)
        {
            CheckValidRgg(rgb);
            return $"\u001CZ{rgb}";
        }

        /// <summary>
        /// Create shadow color constant for use in TEXT and STRING files.
        /// </summary>
        /// <param name="rgb">6-character hex string in form RRGGBB.</param>
        public static string ShadowRgb(string rgb)
        {
            CheckValidRgg(rgb);
            return $"\u001CY{rgb}";
        }
  
        private static void CheckValidRgg(string rgb)
        {
            var isValid = Regex.IsMatch(rgb, "");
            if(!isValid)
            {
                throw new SignColourException();
            }
        }

    }
}
