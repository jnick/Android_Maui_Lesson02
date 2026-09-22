// Пространство имён, содержащее View (компоненты интерфейса) Bluetooth
namespace Lesson02.Presentation.Bluetooth.Views;

// Отдельный компонент-«карточка» одного BLE-устройства (partial, т.к. часть класса из XAML)
public partial class DeviceItemView : ContentView
{
	// Конструктор компонента
	public DeviceItemView()
	{
		// Загружает разметку, описанную в DeviceItemView.xaml
		InitializeComponent();
		// Конец конструктора
	}
	// Конец класса DeviceItemView
}