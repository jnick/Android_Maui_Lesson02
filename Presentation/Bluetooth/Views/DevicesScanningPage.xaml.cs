// Подключаем пространство имён с ViewModel страницы сканирования (для привязки данных)
using Lesson02.Presentation.Bluetooth.ViewModels;

// Пространство имён, содержащее View (страницы) Bluetooth
namespace Lesson02.Presentation.Bluetooth.Views;

// Страница сканирования Bluetooth-устройств (partial, т.к. часть класса генерируется из XAML)
public partial class DevicesScanningPage : ContentPage
{
	// Конструктор страницы; принимает ViewModel через зависимость (DI)
	public DevicesScanningPage(DevicesScanningViewModel viewModel)
	{
		// Подгружаем и инициализируем элементы интерфейса из DevicesScanningPage.xaml
		InitializeComponent();
		// Назначаем ViewModel контекстом привязки — разметка получает доступ к её свойствам и командам
		BindingContext = viewModel;
		// Конец конструктора
	}
	// Конец класса DevicesScanningPage
}