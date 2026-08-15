using CommunityToolkit.Mvvm.ComponentModel;
using Lesson02.Presentation.Bluetooth.Models;

namespace Lesson02.Presentation.Bluetooth.ViewModels;

public partial class DeviceItemViewModel : ObservableObject
{
	[ObservableProperty]
	private string name = string.Empty;

	[ObservableProperty]
	private string id = string.Empty;

	[ObservableProperty]
	private int rssi;

	public DeviceItemViewModel(BleDevice device)
	{
		Update(device);
	}

	public void Update(BleDevice device)
	{
		Name = string.IsNullOrWhiteSpace(device.Name) ? "Неизвестное устройство" : device.Name;
		Id = device.Id;
		Rssi = device.Rssi;
	}
}
