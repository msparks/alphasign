using System;

namespace NogginSign.Protocols;

/// <summary>
/// A command that asks the sign for some data
/// </summary>
/// <typeparam name="TResult">The type of data that the sign's reply contains</typeparam>
public interface ISignRequest<out TResult> : ISignCommand
{
	/// <summary>
	/// How long to wait for the sign to start its reply. This is 3 seconds unless a request needs something else.
	/// </summary>
	TimeSpan ReplyTimeout => TimeSpan.FromSeconds(3);

	/// <summary>
	/// Gets the data from the sign's reply, and throws an exception if the reply is not valid.
	/// </summary>
	/// <param name="reply">The bytes the sign sent back</param>
	TResult ParseReply(byte[] reply);
}
