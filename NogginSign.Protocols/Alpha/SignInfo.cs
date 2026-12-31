using NogginSign.Protocols.Alpha.Constants;
using System;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// General information about a sign
/// </summary>
public class SignInfo
{
	internal SignInfo(string firmware, string firmwareRevision, string firmwareDate, TimeSpan time, TimeFormat timeFormat, bool speakerEnabled, MemoryPool memory)
	{
		Firmware = firmware;
		FirmwareRevision = firmwareRevision;
		FirmwareDate = firmwareDate;
		Time = time;
		TimeFormat = timeFormat;
		SpeakerEnabled = speakerEnabled;
		Memory = memory;
	}

	/// <summary>
	/// The name of the firmware, such as XDF 4.31
	/// </summary>
	public string Firmware { get; }

	/// <summary>
	/// The revision letter of the firmware
	/// </summary>
	public string FirmwareRevision { get; }

	/// <summary>
	/// The month and year the firmware was released, as four digits. 0415 is April of a year ending in 15.
	/// </summary>
	public string FirmwareDate { get; }

	/// <summary>
	/// The time on the sign's clock
	/// </summary>
	public TimeSpan Time { get; }

	public TimeFormat TimeFormat { get; }

	public bool SpeakerEnabled { get; }

	public MemoryPool Memory { get; }
}
