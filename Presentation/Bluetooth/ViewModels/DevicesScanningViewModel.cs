using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lesson02.Services.Bluetooth;
using Plugin.BLE.Abstractions.Contracts;

namespace Lesson02.Presentation.Bluetooth.ViewModels;

public partial class DevicesScanningViewModel : ObservableObject, IDisposable
{
	private readonly IBluetoothService _bluetoothService;
	private readonly CancellationTokenSource _cts = new();

	public ObservableCollection<DeviceItemViewModel> Devices { get; } = [];

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(ScanButtonText))]
	private bool isScanning;

	[ObservableProperty]
	private string statusMessage = string.Empty;

	public string ScanButtonText => IsScanning ? "Остановить" : "Сканировать";

	public DevicesScanningViewModel(IBluetoothService bluetoothService)
	{
		_bluetoothService = bluetoothService;
		_bluetoothService.DeviceDiscovered += OnDeviceDiscovered;
	}

	[RelayCommand]
	private async Task ToggleScan()
	{
		if (IsScanning)
		{
			await StopScanAsync();
			return;
		}

		if (!await EnsureBluetoothAccessAsync())
		{
			return;
		}

		Devices.Clear();
		IsScanning = true;
		System.Diagnostics.Debug.WriteLine($"[BLE] Start scan, state={_bluetoothService.State}");

		try
		{
			await _bluetoothService.StartScanningAsync(_cts.Token);
		}
		catch (Exception ex)
		{
			StatusMessage = $"Ошибка сканирования: {ex.Message}";
			IsScanning = false;
		}
	}

	[RelayCommand]
	private async Task Connect()
	{
		StatusMessage = "Подключение ещё не реализовано";
		await Task.CompletedTask;
	}

	private async Task StopScanAsync()
	{
		try
		{
			await _bluetoothService.StopScanningAsync();
		}
		catch (Exception ex)
		{
			StatusMessage = $"Ошибка остановки: {ex.Message}";
		}
		finally
		{
			IsScanning = false;
		}
	}

	private async Task<bool> EnsureBluetoothAccessAsync()
	{
		if (!_bluetoothService.IsAvailable)
		{
			StatusMessage = "Bluetooth недоступен на этом устройстве";
			return false;
		}

		if (!await RequestPermissionsAsync())
		{
			StatusMessage = "Нет доступа к Bluetooth. Проверьте разрешения.";
			return false;
		}

		if (DeviceInfo.Platform == DevicePlatform.Android)
		{
			if (_bluetoothService.State == BluetoothState.Unauthorized)
			{
				StatusMessage = "Bluetooth запрещён. Разрешите доступ в настройках и повторите.";
				return false;
			}

			if (!_bluetoothService.IsOn)
			{
				StatusMessage = "Bluetooth выключен. Включите Bluetooth.";
				return false;
			}
		}

		return true;
	}

	private async Task<bool> RequestPermissionsAsync()
	{
		if (DeviceInfo.Platform == DevicePlatform.Android)
		{
			var locationStatus = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
			if (locationStatus != PermissionStatus.Granted)
			{
				locationStatus = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
			}

			if (locationStatus != PermissionStatus.Granted)
			{
				return false;
			}

			if (OperatingSystem.IsAndroidVersionAtLeast(31))
			{
				var bluetoothStatus = await Permissions.CheckStatusAsync<Permissions.Bluetooth>();
				if (bluetoothStatus != PermissionStatus.Granted)
				{
					bluetoothStatus = await Permissions.RequestAsync<Permissions.Bluetooth>();
				}

				return bluetoothStatus == PermissionStatus.Granted;
			}

			return true;
		}

		return true;
	}

	private void OnDeviceDiscovered(object? sender, Models.BleDevice device)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			var existing = Devices.FirstOrDefault(d => d.Id == device.Id);
			if (existing is null)
			{
				Devices.Add(new DeviceItemViewModel(device));
			}
			else
			{
				existing.Update(device);
			}
		});
	}

	public void Dispose()
	{
		_bluetoothService.DeviceDiscovered -= OnDeviceDiscovered;
		_cts.Cancel();
		_cts.Dispose();
	}
}
