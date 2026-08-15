using CommunityToolkit.Mvvm.Input;

namespace Lesson02.Presentation.Main.ViewModels;

public partial class MainViewModel
{
	[RelayCommand]
	private async Task GoToDevicesScanning()
	{
		await Shell.Current.GoToAsync("devices/scanning");
	}
}
