// Подключаем пространство имён с моделями данных Bluetooth (класс BleDevice)
using Lesson02.Presentation.Bluetooth.Models;
// Подключаем библиотеку Plugin.BLE — основную библиотеку для работы с Bluetooth Low Energy
using Plugin.BLE;
// Подключаем контракты (интерфейсы) библиотеки Plugin.BLE (IAdapter, IDevice и т.д.)
using Plugin.BLE.Abstractions.Contracts;
// Подключаем типы аргументов событий (DeviceEventArgs, BluetoothStateChangedArgs)
using Plugin.BLE.Abstractions.EventArgs;

// Пространство имён сервисов Bluetooth приложения
namespace Lesson02.Services.Bluetooth;

// Реализация IBluetoothService: инкапсулирует работу с BLE-адаптером, поддерживает освобождение ресурсов
public class BluetoothService : IBluetoothService, IDisposable
{
	// Поле с адаптером BLE — низкоуровневый объект для сканирования/подключения
	private readonly IAdapter _adapter;
	// Токен отмены для текущего сканирования (null, если сканирование не запущено)
	private CancellationTokenSource? _scanCts;
	// Задача, представляющая текущий процесс сканирования (нужна, чтобы можно было дождаться его остановки)
	private Task? _scanTask;

	// Конструктор: инициализирует сервис Bluetooth
	public BluetoothService()
	{
		// Получаем адаптер платформы из статической точки входа библиотеки Plugin.BLE
		_adapter = CrossBluetoothLE.Current.Adapter;
		// Подписываемся на событие изменения состояния Bluetooth (вкл/выкл/нет доступа и т.д.)
		CrossBluetoothLE.Current.StateChanged += OnStateChanged;
		// Пишем в консоль стартовое сообщение с текущим состоянием Bluetooth
		Console.WriteLine($"[BLE] Adapter created, initial state={State}");
		// Конец конструктора
	}

	// Свойство: текущее состояние Bluetooth (Вкл, Выкл, Unauthorized и т.п.) — берём из библиотеки
	public BluetoothState State => CrossBluetoothLE.Current.State;

	// Свойство: доступен ли Bluetooth (состояние не "Unknown", т.е. мы знаем, что на устройстве есть модуль)
	public bool IsAvailable => State != BluetoothState.Unknown;

	// Свойство: включён ли Bluetooth (состояние равно On)
	public bool IsOn => State == BluetoothState.On;

	// Событие: публикуется, когда было найдено (обнаружено) новое BLE-устройство
	public event EventHandler<BleDevice>? DeviceDiscovered;

	// Метод: запускает сканирование BLE-устройств (асинхронный)
	public async Task StartScanningAsync(CancellationToken cancellationToken)
	{
		// Логируем запуск сканирования и текущее состояние
		Console.WriteLine($"[BLE] StartScanning, state={State}");
		// Создаём токен отмены, связанный с внешним токеном (чтобы можно было отменить и извне, и внутри)
		_scanCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		// Подписываемся на событие, срабатывающее при каждом обнаруженном устройстве
		_adapter.DeviceDiscovered += OnDeviceDiscovered;
		// Запускаем сканирование в фоне: allowDuplicatesKey=true (разрешаем повторные сигналы) и передаём токен отмены
		_scanTask = _adapter.StartScanningForDevicesAsync(allowDuplicatesKey: true, cancellationToken: _scanCts.Token);
		// Фиктивный await, чтобы метод оставался асинхронным (само сканирование уже идёт в фоне)
		await Task.CompletedTask;
		// Конец метода StartScanningAsync
	}

	// Метод: останавливает сканирование (асинхронный)
	public async Task StopScanningAsync()
	{
		// Логируем остановку сканирования
		Console.WriteLine($"[BLE] StopScanning, state={State}");
		// Отписываемся от события обнаружения устройств
		_adapter.DeviceDiscovered -= OnDeviceDiscovered;
		// Запрашиваем отмену текущего сканирования (если оно идёт)
		_scanCts?.Cancel();

		// Если задача сканирования существует
		if (_scanTask is not null)
		{
			// Начало try — пробуем дождаться завершения задачи
			try
			{
				// Ожидаем завершения задачи сканирования
				await _scanTask;
			}
			// Ловим исключение отмены операции (нормальная ситуация при остановке)
			catch (OperationCanceledException)
			{
				// Намеренно ничего не делаем — отмена ожидаема
			}
			// Конец try/catch

			// Обнуляем ссылку на задачу, т.к. она завершена
			_scanTask = null;
		}
		// Конец условия

		// Освобождаем ресурсы токена отмены
		_scanCts?.Dispose();
		// Обнуляем ссылку на токен
		_scanCts = null;

		// Явно просим адаптер прекратить сканирование и ждём завершения
		await _adapter.StopScanningForDevicesAsync();
		// Конец метода StopScanningAsync
	}

	// Обработчик события изменения состояния Bluetooth
	private void OnStateChanged(object? sender, Plugin.BLE.Abstractions.EventArgs.BluetoothStateChangedArgs e)
	{
		// Логируем переход состояния Bluetooth (например, "On -> Off")
		Console.WriteLine($"[BLE] StateChanged: {e.OldState} -> {e.NewState}");
		// Конец обработчика OnStateChanged
	}

	// Обработчик события обнаружения нового BLE-устройства
	private void OnDeviceDiscovered(object? sender, DeviceEventArgs e)
	{
		// Логируем имя, ID и уровень сигнала (RSSI) найденного устройства
		Console.WriteLine($"[BLE] Discovered: {e.Device.Name ?? "<no name>"} id={e.Device.Id} rssi={e.Device.Rssi}");
		// Создаём нашу DTO-модель (объект BleDevice) на основе данных из библиотеки
		var device = new BleDevice
		// Начало инициализации свойств объекта
		{
			// Переносим имя устройства (может быть null, если устройство не сообщило имя)
			Name = e.Device.Name,
			// Переносим его идентификатор в строковом виде
			Id = e.Device.Id.ToString(),
			// Переносим уровень сигнала RSSI
			Rssi = e.Device.Rssi
			// Конец инициализации свойств
		};

		// Вызываем наше событие DeviceDiscovered, чтобы подписчики (ViewModel) узнали о новом устройстве
		DeviceDiscovered?.Invoke(this, device);
		// Конец обработчика OnDeviceDiscovered
	}

	// Метод освобождения ресурсов (реализация IDisposable)
	public void Dispose()
	{
		// Отписываемся от события изменения состояния Bluetooth
		CrossBluetoothLE.Current.StateChanged -= OnStateChanged;
		// Отписываемся от события обнаружения устройств
		_adapter.DeviceDiscovered -= OnDeviceDiscovered;
		// Отменяем текущее сканирование, если оно идёт
		_scanCts?.Cancel();
		// Освобождаем ресурсы токена отмены
		_scanCts?.Dispose();
		// Конец метода Dispose
	}
	// Конец класса BluetoothService
}