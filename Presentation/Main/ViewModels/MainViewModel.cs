// Подключаем пространство имён CommunityToolkit.Mvvm.Input, где определён атрибут [RelayCommand]
using CommunityToolkit.Mvvm.Input;

// Пространство имён с ViewModel главного экрана
namespace Lesson02.Presentation.Main.ViewModels;

// ViewModel главной страницы (partial — генератор кода добавит команды из атрибутов)
public partial class MainViewModel
{
	// Атрибут: генерирует команду GoToDevicesScanningCommand из метода ниже (для привязки к кнопке в XAML)
	[RelayCommand]
	// Метод-обработчик перехода на страницу сканирования устройств (асинхронный)
	private async Task GoToDevicesScanning()
	{
		// Переходим на страницу по зарегистрированному в Shell маршруту "devices/scanning"
		await Shell.Current.GoToAsync("devices/scanning");
		// Конец метода GoToDevicesScanning
	}
	// Конец класса MainViewModel
}