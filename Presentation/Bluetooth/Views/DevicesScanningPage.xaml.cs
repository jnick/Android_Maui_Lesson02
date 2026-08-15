using Lesson02.Presentation.Bluetooth.ViewModels;

namespace Lesson02.Presentation.Bluetooth.Views;

public partial class DevicesScanningPage : ContentPage
{
	public DevicesScanningPage(DevicesScanningViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
