using Lesson02.Presentation.Bluetooth.Views;

namespace Lesson02;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("devices/scanning", typeof(DevicesScanningPage));
	}
}
