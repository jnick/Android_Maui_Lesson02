// Подключаем пространство имён с моделями данных Bluetooth (класс BleDevice)
using Lesson02.Presentation.Bluetooth.Models;
// Подключаем типы контрактов библиотеки Plugin.BLE (например, BluetoothState)
using Plugin.BLE.Abstractions.Contracts;

// Пространство имён сервисов Bluetooth приложения
namespace Lesson02.Services.Bluetooth;

// Интерфейс сервиса Bluetooth: описывает контракт, который реализует BluetoothService
public interface IBluetoothService
{
	// Свойство: текущее состояние Bluetooth (Вкл, Выкл, Unauthorized и т.д.)
	BluetoothState State { get; }

	// Свойство: доступен ли Bluetooth-модуль на устройстве
	bool IsAvailable { get; }

	// Свойство: включён ли Bluetooth в данный момент
	bool IsOn { get; }

	// Событие: уведомляет подписчиков об обнаружении нового BLE-устройства
	event EventHandler<BleDevice>? DeviceDiscovered;

	// Метод: запускает сканирование BLE-устройств; принимает токен отмены для возможности остановки
	Task StartScanningAsync(CancellationToken cancellationToken);

	// Метод: останавливает текущее сканирование BLE-устройств
	Task StopScanningAsync();
	// Конец интерфейса IBluetoothService
}