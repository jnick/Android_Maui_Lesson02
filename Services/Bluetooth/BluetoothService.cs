using Lesson02.Presentation.Bluetooth.Models;
using Plugin.BLE;
using Plugin.BLE.Abstractions.Contracts;
using Plugin.BLE.Abstractions.EventArgs;

namespace Lesson02.Services.Bluetooth;

public class BluetoothService : IBluetoothService, IDisposable
{
	private readonly IAdapter _adapter;
	private CancellationTokenSource? _scanCts;
	private Task? _scanTask;

	public BluetoothService()
	{
		_adapter = CrossBluetoothLE.Current.Adapter;
		CrossBluetoothLE.Current.StateChanged += OnStateChanged;
		Console.WriteLine($"[BLE] Adapter created, initial state={State}");
	}

	public BluetoothState State => CrossBluetoothLE.Current.State;

	public bool IsAvailable => State != BluetoothState.Unknown;

	public bool IsOn => State == BluetoothState.On;

	public event EventHandler<BleDevice>? DeviceDiscovered;

	public async Task StartScanningAsync(CancellationToken cancellationToken)
	{
		Console.WriteLine($"[BLE] StartScanning, state={State}");
		_scanCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		_adapter.DeviceDiscovered += OnDeviceDiscovered;
		_scanTask = _adapter.StartScanningForDevicesAsync(allowDuplicatesKey: true, cancellationToken: _scanCts.Token);
		await Task.CompletedTask;
	}

	public async Task StopScanningAsync()
	{
		Console.WriteLine($"[BLE] StopScanning, state={State}");
		_adapter.DeviceDiscovered -= OnDeviceDiscovered;
		_scanCts?.Cancel();

		if (_scanTask is not null)
		{
			try
			{
				await _scanTask;
			}
			catch (OperationCanceledException)
			{
			}

			_scanTask = null;
		}

		_scanCts?.Dispose();
		_scanCts = null;

		await _adapter.StopScanningForDevicesAsync();
	}

	private void OnStateChanged(object? sender, Plugin.BLE.Abstractions.EventArgs.BluetoothStateChangedArgs e)
	{
		Console.WriteLine($"[BLE] StateChanged: {e.OldState} -> {e.NewState}");
	}

	private void OnDeviceDiscovered(object? sender, DeviceEventArgs e)
	{
		Console.WriteLine($"[BLE] Discovered: {e.Device.Name ?? "<no name>"} id={e.Device.Id} rssi={e.Device.Rssi}");
		var device = new BleDevice
		{
			Name = e.Device.Name,
			Id = e.Device.Id.ToString(),
			Rssi = e.Device.Rssi
		};

		DeviceDiscovered?.Invoke(this, device);
	}

	public void Dispose()
	{
		CrossBluetoothLE.Current.StateChanged -= OnStateChanged;
		_adapter.DeviceDiscovered -= OnDeviceDiscovered;
		_scanCts?.Cancel();
		_scanCts?.Dispose();
	}
}
