// Подключаем пространство имён с ViewModel страницы сканирования Bluetooth-устройств
using Lesson02.Presentation.Bluetooth.ViewModels;
// Подключаем пространство имён с View (страницами) Bluetooth
using Lesson02.Presentation.Bluetooth.Views;
// Подключаем пространство имён с ViewModel главной страницы
using Lesson02.Presentation.Main.ViewModels;
// Подключаем пространство имён с View (страницами) главного экрана
using Lesson02.Presentation.Main.Views;
// Подключаем пространство имён с сервисом Bluetooth
using Lesson02.Services.Bluetooth;
// Подключаем пространство имён Microsoft.Extensions.Logging (для настройки логирования)
using Microsoft.Extensions.Logging;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Статический класс-точка входа приложения (MAUI сам вызывает его при запуске)
public static class MauiProgram
{
	// Метод, который создаёт и возвращает готовое приложение MAUI
	public static MauiApp CreateMauiApp()
	{
		// Создаём билдер (построитель) приложения MAUI
		var builder = MauiApp.CreateBuilder();
		// Настраиваем приложение в цепочке вызовов:
		builder
			// Используем наш класс App в качестве корневого класса приложения
			.UseMauiApp<App>()
			// Настраиваем шрифты, доступные в приложении
			.ConfigureFonts(fonts =>
			// Начало лямбда-выражения, в котором добавляются шрифты
			{
				// Добавляем файл OpenSans-Regular.ttf с псевдонимом "OpenSansRegular"
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				// Добавляем файл OpenSans-Semibold.ttf с псевдонимом "OpenSansSemibold"
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				// Конец лямбда-выражения
			});
			// Конец цепочки настройки

		// Регистрируем MainViewModel в контейнере DI как синглтон (одна на всё приложение)
		builder.Services.AddSingleton<MainViewModel>();
		// Регистрируем MainPage как синглтон (страница главного экрана)
		builder.Services.AddSingleton<MainPage>();
		// Регистрируем реализацию IBluetoothService — BluetoothService (синглтон)
		builder.Services.AddSingleton<IBluetoothService, BluetoothService>();
		// Регистрируем DevicesScanningViewModel как синглтон
		builder.Services.AddSingleton<DevicesScanningViewModel>();
		// Регистрируем DevicesScanningPage (страница сканирования) как синглтон
		builder.Services.AddSingleton<DevicesScanningPage>();

// Директива препроцессора: код ниже попадёт в сборку только в режиме DEBUG
#if DEBUG
		// Добавляем вывод логов в окно отладки (Debug output)
		builder.Logging.AddDebug();
// Конец блока условия DEBUG
#endif

		// Собираем и возвращаем готовый MauiApp
		return builder.Build();
		// Конец метода CreateMauiApp
	}
	// Конец класса MauiProgram
}