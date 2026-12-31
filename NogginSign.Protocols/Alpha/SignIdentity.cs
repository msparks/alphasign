using NogginSign.Protocols.Alpha.Constants;

namespace NogginSign.Protocols.Alpha;

/// <summary>
/// What type of sign this is, and its address
/// </summary>
public class SignIdentity
{
	internal SignIdentity(string typeCode, int address, SerialErrors errors)
	{
		TypeCode = typeCode;
		Address = address;
		Errors = errors;
	}

	/// <summary>
	/// The sign's own code for its type, from table 5 of the protocol manual. For example, b is a 4160C.
	/// </summary>
	public string TypeCode { get; }

	/// <summary>
	/// The sign's serial address, from 0 to 255
	/// </summary>
	public int Address { get; }

	/// <summary>
	/// Problems the sign has had with what it received
	/// </summary>
	public SerialErrors Errors { get; }
}
