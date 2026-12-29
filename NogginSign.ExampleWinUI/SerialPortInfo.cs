using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;

namespace NogginSign.ExampleWinUI;

/// <summary>
/// A serial port, with the name of the device that Windows shows in Device Manager
/// </summary>
public class SerialPortInfo
{
	public SerialPortInfo(string portName, string description, bool isBluetooth)
	{
		PortName = portName;
		Description = description;
		IsBluetooth = isBluetooth;
	}

	public string PortName { get; }

	public string Description { get; }

	public bool IsBluetooth { get; }

	/// <summary>
	/// Finds the available ports. Bluetooth ports are last, because a sign is unlikely to be on one.
	/// </summary>
	public static List<SerialPortInfo> GetAll()
	{
		var devices = GetDevices();

		return SerialPort.GetPortNames()
			.Distinct()
			.Select(name => devices.TryGetValue(name, out var device) ? device : new SerialPortInfo(name, name, false))
			.OrderBy(port => port.IsBluetooth)
			.ThenBy(port => port.PortName.Length)
			.ThenBy(port => port.PortName)
			.ToList();
	}

	private static Dictionary<string, SerialPortInfo> GetDevices()
	{
		var devices = new Dictionary<string, SerialPortInfo>();
		try
		{
			using var searcher = new ManagementObjectSearcher("SELECT Name, PNPDeviceID FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");
			using var results = searcher.Get();
			foreach (var device in results)
			{
				var name = device["Name"] as string ?? "";
				var match = Regex.Match(name, @"\((COM\d+)\)");
				if (!match.Success)
				{
					continue;
				}

				var portName = match.Groups[1].Value;
				var description = $"{portName} - {name.Replace(match.Value, "").Trim()}";
				var isBluetooth = (device["PNPDeviceID"] as string ?? "").StartsWith("BTH", StringComparison.OrdinalIgnoreCase);
				devices[portName] = new SerialPortInfo(portName, description, isBluetooth);
			}
		}
		catch (Exception ex) when (ex is ManagementException || ex is System.Runtime.InteropServices.COMException)
		{
			// The ports can still be used without their device names
		}

		return devices;
	}
}
