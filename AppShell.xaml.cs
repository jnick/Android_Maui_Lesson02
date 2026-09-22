// Подключаем пространство имён с View (страницами) Bluetooth, чтобы зарегистрировать маршрут
using Lesson02.Presentation.Bluetooth.Views;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Оболочка приложения Shell (каркас навигации) — partial, т.к. часть класса генерируется из XAML
public partial class AppShell : Shell
{
	// Конструктор оболочки
	public AppShell()
	{
		// Загружаем разметку оболочки из AppShell.xaml
		InitializeComponent();
		// Регистрируем маршрут "devices/scanning", по которому Shell будет создавать страницу DevicesScanningPage
		Routing.RegisterRoute("devices/scanning", typeof(DevicesScanningPage));
		// Конец конструктора
	}
	// Конец класса AppShell
}