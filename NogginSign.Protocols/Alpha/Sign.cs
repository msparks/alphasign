using NogginSign.Protocols.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace NogginSign.Protocols.Alpha;

public sealed class Sign : ISign, IDisposable
{
	private const int WriteTimeoutMilliseconds = 3000;

	/// <summary>
	/// How long to wait for each byte of a reply after it has started
	/// </summary>
	private const int ReadTimeoutMilliseconds = 3000;

	/// <summary>
	/// How long the sign needs after its memory is cleared or allocated, before anything else is sent
	/// </summary>
	private const int ClearMemoryDelayMilliseconds = 1000;

	/// <summary>
	/// How long the sign needs between the size of a picture and its first row. The manual says at least 100.
	/// </summary>
	private const int PictureDelayMilliseconds = 150;

	private readonly string _portName;

	private SerialPort _port;

	/// <param name="portName">The serial port the sign is on, such as COM6. The first port found is used if this is not set.</param>
	public Sign(string portName = null)
	{
		_portName = portName;
	}

	/// <summary>
	/// Are we connected via USB serial to a sign
	/// </summary>
	public bool Connected => _port != null && _port.IsOpen;

	/// <inheritdoc />
	public void Connect()
	{
		Disconnect();

		var portName = _portName ?? FindFirstPortName();
		var port = new SerialPort(portName, 38400, Parity.None, 8, StopBits.One)
		{
			WriteTimeout = WriteTimeoutMilliseconds
		};

		try
		{
			port.Open();
		}
		catch (Exception ex) when (IsPortException(ex))
		{
			port.Dispose();
			throw new NogginSignConnectionException($"Could not open {portName}. {ex.Message}", ex);
		}

		_port = port;
	}

	/// <inheritdoc />
	public string Send(ISignCommand command)
	{
		Contract.Requires(command != null);
		if (!Connected)
		{
			throw new NogginSignConnectionException("No sign is connected");
		}

		var commandText = command.ToString();
		if (command is SignPicture picture)
		{
			Write(commandText.Substring(0, picture.RowsIndex));
			Thread.Sleep(PictureDelayMilliseconds);
			Write(commandText.Substring(picture.RowsIndex));
		}
		else
		{
			Write(commandText);
		}

		if (command is ClearMemory || command is AllocateMemory)
		{
			Thread.Sleep(ClearMemoryDelayMilliseconds);
		}

		return commandText;
	}

	/// <inheritdoc />
	public TResult Read<TResult>(ISignRequest<TResult> request)
	{
		Contract.Requires(request != null);
		if (!Connected)
		{
			throw new NogginSignConnectionException("No sign is connected");
		}

		try
		{
			// Anything already received is not the reply to this request
			_port.DiscardInBuffer();
		}
		catch (Exception ex) when (IsPortException(ex))
		{
			throw new NogginSignConnectionException($"Could not read from {_port.PortName}. {ex.Message}", ex);
		}

		// The sign replies in the format of the request. In the 1-byte format, an underscore in a message can't be mistaken for a control code.
		Write(Packet.ToOneByteFormat(request.ToString()));
		return request.ParseReply(ReceiveReply(request.ReplyTimeout));
	}

	private void Write(string packet)
	{
		try
		{
			_port.Write(packet);
		}
		catch (Exception ex) when (IsPortException(ex))
		{
			throw new NogginSignConnectionException($"Could not send to {_port.PortName}. {ex.Message}", ex);
		}
	}

	/// <summary>
	/// Reads bytes until the end of a packet. SerialPort's text methods are not used because they change bytes that are not ASCII.
	/// </summary>
	/// <param name="startTimeout">How long to wait for the first byte</param>
	private byte[] ReceiveReply(TimeSpan startTimeout)
	{
		var reply = new List<byte>();
		try
		{
			_port.ReadTimeout = (int)startTimeout.TotalMilliseconds;
			int value;
			do
			{
				value = _port.ReadByte();
				if (value < 0)
				{
					throw new IOException("The port was closed");
				}
				reply.Add((byte)value);
				_port.ReadTimeout = ReadTimeoutMilliseconds;
			}
			while (value != Reply.EndOfTransmission);
		}
		catch (TimeoutException ex)
		{
			throw new NogginSignReplyException(reply.Count == 0
				? $"The sign on {_port.PortName} did not reply"
				: $"The sign on {_port.PortName} did not finish its reply. {Reply.Describe(reply.ToArray())}", ex);
		}
		catch (Exception ex) when (IsPortException(ex))
		{
			throw new NogginSignConnectionException($"Could not read from {_port.PortName}. {ex.Message}", ex);
		}

		return reply.ToArray();
	}

	/// <summary>
	/// Closes the connection to the sign. It can be opened again with <see cref="Connect"/>.
	/// </summary>
	public void Disconnect()
	{
		_port?.Dispose();
		_port = null;
	}

	/// <inheritdoc />
	public void Dispose()
	{
		Disconnect();
	}

	private static string FindFirstPortName()
	{
		string[] availablePorts;
		try
		{
			availablePorts = SerialPort.GetPortNames();
		}
		catch (PlatformNotSupportedException ex)
		{
			throw new NogginSignConnectionException("Serial ports are not supported on this platform", ex);
		}

		if (availablePorts.Length == 0)
		{
			throw new NogginSignConnectionException("No COM Port devices found");
		}

		return availablePorts[0];
	}

	/// <summary>
	/// Is this one of the exceptions that SerialPort throws when a port is missing, in use or not responding
	/// </summary>
	private static bool IsPortException(Exception ex)
	{
		return ex is IOException
			|| ex is UnauthorizedAccessException
			|| ex is TimeoutException
			|| ex is InvalidOperationException
			|| ex is ArgumentException
			|| ex is PlatformNotSupportedException;
	}
}
