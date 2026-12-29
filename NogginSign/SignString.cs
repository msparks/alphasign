using NogginSign.Constants;
using System.Globalization;

namespace NogginSign
{
	/// <summary>
	/// A short piece of data that can be shown inside a <see cref="SignText"/>.
	/// Sending a new value updates it on the sign, without sending the text again.
	/// </summary>
	public class SignString : SignFile
	{
		private const int DefaultSize = 32;
		private const int MaxSize = 125;

		private readonly Packet _packet;

		/// <param name="text">The data to show</param>
		/// <param name="label">The label of the string on the sign. It must be different from the labels of the texts.</param>
		/// <param name="size">
		/// The most characters this can hold, up to 125. If this is not set it is 32, or longer if the data needs it.
		/// The size on the sign is fixed when its memory is allocated, so set this when the data will change,
		/// to get an exception if a new value is too long.
		/// </param>
		public SignString(string text, string label = "1", int? size = null)
			: base(label, text, size, DefaultSize, MaxSize)
		{
			Text = text;
			_packet = new Packet($"{CommandCodes.WRITE_STRING}{Label}{Text}");
		}

		public string Text { get; }

		/// <summary>
		/// Put this in the text of a <see cref="SignText"/> to show the string there
		/// </summary>
		public string InsertCode => PacketConstants.CALL_STRING + Label;

		public override string ToString()
		{
			return _packet.ToString();
		}

		internal override string ToAllocation()
		{
			return $"{Label}B{CommandCodes.LOCKED}{Size.ToString("X4", CultureInfo.InvariantCulture)}0000";
		}
	}
}
