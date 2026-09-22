// Подключаем базовый класс ObservableObject из CommunityToolkit.Mvvm
using CommunityToolkit.Mvvm.ComponentModel;
// Подключаем модель данных BleDevice
using Lesson02.Presentation.Bluetooth.Models;

// Пространство имён с ViewModel Bluetooth-функциональности
namespace Lesson02.Presentation.Bluetooth.ViewModels;

// ViewModel одного устройства в списке; ObservableObject позволяет UI обновляться при изменении свойств
public partial class DeviceItemViewModel : ObservableObject
{
	// Атрибут: генерирует свойство Name с уведомлением UI
	[ObservableProperty]
	// Поле-основа свойства Name (по умолчанию пустая строка)
	private string name = string.Empty;

	// Атрибут: генерирует свойство Id с уведомлением UI
	[ObservableProperty]
	// Поле-основа свойства Id
	private string id = string.Empty;

	// Атрибут: генерирует свойство Rssi с уведомлением UI
	[ObservableProperty]
	// Поле-основа свойства Rssi (уровень сигнала)
	private int rssi;

	// Конструктор: создаёт ViewModel на основе данных найденного устройства
	public DeviceItemViewModel(BleDevice device)
	{
		// Заполняем свойства из модели устройства
		Update(device);
		// Конец конструктора
	}

	// Метод: обновляет данные ViewModel из модели устройства (вызывается при повторном обнаружении)
	public void Update(BleDevice device)
	{
		// Имя: если пустое — подставляем «Неизвестное устройство»
		Name = string.IsNullOrWhiteSpace(device.Name) ? "Неизвестное устройство" : device.Name;
		// Сохраняем идентификатор устройства
		Id = device.Id;
		// Сохраняем актуальный уровень сигнала RSSI
		Rssi = device.Rssi;
		// Конец метода Update
	}
	// Конец класса DeviceItemViewModel
}