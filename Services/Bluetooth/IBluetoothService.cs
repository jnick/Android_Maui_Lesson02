using Lesson02.Presentation.Bluetooth.Models;
using Plugin.BLE.Abstractions.Contracts;

namespace Lesson02.Services.Bluetooth;

public interface IBluetoothService
{
	BluetoothState State { get; }

	bool IsAvailable { get; }

	bool IsOn { get; }

	event EventHandler<BleDevice>? DeviceDiscovered;

	Task StartScanningAsync(CancellationToken cancellationToken);

	Task StopScanningAsync();
}
