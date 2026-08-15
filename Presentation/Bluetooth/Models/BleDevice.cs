namespace Lesson02.Presentation.Bluetooth.Models;

public class BleDevice
{
	public string Name { get; init; } = string.Empty;

	public string Id { get; init; } = string.Empty;

	public int Rssi { get; init; }

	public bool IsConnected { get; init; }
}
