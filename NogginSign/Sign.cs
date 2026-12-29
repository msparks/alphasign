using NogginSign.Exceptions;
using System;
using System.Diagnostics.Contracts;
using System.IO;
using System.IO.Ports;
using System.Threading;

namespace NogginSign
{
	public sealed class Sign : ISign, IDisposable
	{
		private const int WriteTimeoutMilliseconds = 3000;

		/// <summary>
		/// How long the sign needs after its memory is cleared or allocated, before anything else is sent
		/// </summary>
		private const int ClearMemoryDelayMilliseconds = 1000;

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
			try
			{
				_port.Write(commandText);
			}
			catch (Exception ex) when (IsPortException(ex))
			{
				throw new NogginSignConnectionException($"Could not send to {_port.PortName}. {ex.Message}", ex);
			}

			if (command is ClearMemory || command is AllocateMemory)
			{
				Thread.Sleep(ClearMemoryDelayMilliseconds);
			}

			return commandText;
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
}
