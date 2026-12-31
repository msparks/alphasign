using System;

namespace NogginSign.Protocols;

public interface ISign
{
	/// <summary>
	/// Is the sign currently connected
	/// </summary>
	bool Connected { get; }

	/// <summary>
	/// Connects to the sign and thows an exception if there was a problem with this.
	/// </summary>
	void Connect();

	/// <summary>
	/// Sends a command to the sign
	/// </summary>
	string Send(ISignCommand command);

	/// <summary>
	/// Asks the sign for some data and waits for its reply.
	/// Throws NotSupportedException if this type of sign can only be sent to.
	/// </summary>
	/// <param name="request">What to ask for</param>
	TResult Read<TResult>(ISignRequest<TResult> request)
	{
		// Implemented here so that classes written before this method was added still work
		throw new NotSupportedException($"{GetType().Name} does not support reading");
	}
}
