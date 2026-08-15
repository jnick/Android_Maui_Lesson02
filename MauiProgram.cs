using Lesson02.Presentation.Bluetooth.ViewModels;
using Lesson02.Presentation.Bluetooth.Views;
using Lesson02.Presentation.Main.ViewModels;
using Lesson02.Presentation.Main.Views;
using Lesson02.Services.Bluetooth;
using Microsoft.Extensions.Logging;

namespace Lesson02;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<MainViewModel>();
		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddSingleton<IBluetoothService, BluetoothService>();
		builder.Services.AddSingleton<DevicesScanningViewModel>();
		builder.Services.AddSingleton<DevicesScanningPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
