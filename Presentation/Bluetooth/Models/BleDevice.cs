// Пространство имён с моделями данных Bluetooth-функциональности
namespace Lesson02.Presentation.Bluetooth.Models;

// DTO-модель BLE-устройства, передаваемая между сервисом и ViewModel
public class BleDevice
{
	// Название устройства (пустая строка, если устройство не сообщило имя)
	public string Name { get; init; } = string.Empty;

	// Уникальный идентификатор устройства (в строковом виде)
	public string Id { get; init; } = string.Empty;

	// Уровень сигнала RSSI (чем ближе устройство, тем значение больше по модулю ближе к 0)
	public int Rssi { get; init; }

	// Флаг подключения (зарезервирован — используется при будущей реализации подключения)
	public bool IsConnected { get; init; }
	// Конец класса BleDevice
}