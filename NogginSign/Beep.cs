using NogginSign.Constants;
using System;
using System.Globalization;

namespace NogginSign
{
	/// <summary>
	/// Makes the sign beep.
	/// </summary>
	public class Beep : ISignCommand
	{
		private readonly Packet _packet;

		/// <param name="frequency">The pitch, from 0 to 254. This is not in Hz, and some signs play every beep at the same pitch.</param>
		/// <param name="duration">The length of the beep in seconds, from 0.1 to 1.5. Rounded to the nearest 0.1.</param>
		/// <param name="repeat">How many times to repeat the beep, from 0 to 15</param>
		public Beep(int frequency = 0, double duration = 0.1, int repeat = 0)
		{
			if (frequency < 0 || frequency > 254)
			{
				throw new ArgumentOutOfRangeException(nameof(frequency), frequency, "The frequency must be from 0 to 254");
			}

			// Written this way round so that NaN is rejected too
			if (!(duration >= 0.1 && duration <= 1.5))
			{
				throw new ArgumentOutOfRangeException(nameof(duration), duration, "The duration must be from 0.1 to 1.5 seconds");
			}

			if (repeat < 0 || repeat > 15)
			{
				throw new ArgumentOutOfRangeException(nameof(repeat), repeat, "The number of repeats must be from 0 to 15");
			}

			// Rounded because 0.3 / 0.1 is slightly less than 3
			var tenths = (int)Math.Round(duration * 10);
			var settings = string.Format(CultureInfo.InvariantCulture, "{0:X2}{1:X}{2:X}", frequency, tenths, repeat);
			_packet = new Packet($"{CommandCodes.WRITE_SPECIAL}(2{settings}");
		}

		public override string ToString()
		{
			return _packet.ToString();
		}
	}
}
