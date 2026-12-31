using NogginSign.Protocols.Exceptions;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace NogginSign.Protocols;

/// <summary>
/// A simple implementation of ISign that will just let you know the command codes generated without a real connected sign.
/// </summary>
public class FakeSign : ISign
{
	public bool Connected => true;

	/// <summary>
	/// The replies to give to <see cref="Read"/>, in order. Each one is the bytes that a real sign would send.
	/// </summary>
	public Queue<byte[]> Replies { get; } = new Queue<byte[]>();

	public void Connect()
	{
	}

	public string Send(ISignCommand command)
	{
		Contract.Requires(command != null);
		var commandText = command.ToString();
		return commandText;
	}

	/// <summary>
	/// Uses the next of the <see cref="Replies"/>
	/// </summary>
	public TResult Read<TResult>(ISignRequest<TResult> request)
	{
		Contract.Requires(request != null);
		if (Replies.Count == 0)
		{
			throw new NogginSignReplyException("The fake sign has no replies left");
		}

		return request.ParseReply(Replies.Dequeue());
	}
}
