// Подключаем пространство имён с ObservableCollection (коллекция, уведомляющая UI об изменениях)
using System.Collections.ObjectModel;
// Подключаем базовый класс ObservableObject из CommunityToolkit.Mvvm
using CommunityToolkit.Mvvm.ComponentModel;
// Подключаем атрибут [RelayCommand] для генерации команд
using CommunityToolkit.Mvvm.Input;
// Подключаем наш сервис Bluetooth
using Lesson02.Services.Bluetooth;
// Подключаем типы Plugin.BLE, например перечисление BluetoothState
using Plugin.BLE.Abstractions.Contracts;

// Пространство имён с ViewModel Bluetooth-функциональности
namespace Lesson02.Presentation.Bluetooth.ViewModels;

// ViewModel страницы сканирования; ObservableObject — уведомляет UI об изменении свойств; IDisposable — освобождает ресурсы
public partial class DevicesScanningViewModel : ObservableObject, IDisposable
{
	// Ссылка на сервис Bluetooth (внедрена через конструктор, DI)
	private readonly IBluetoothService _bluetoothService;
	// Токен отмены для всего жизненного цикла страницы (отменяет сканирование при закрытии/освобождении)
	private readonly CancellationTokenSource _cts = new();

	// Коллекция найденных устройств, отображаемая в списке; инициализирована пустой
	public ObservableCollection<DeviceItemViewModel> Devices { get; } = [];

	// Атрибут: генерирует свойство IsScanning и уведомление UI при его изменении
	[ObservableProperty]
	// Атрибут: также уведомляет UI об обновлении свойства ScanButtonText при изменении IsScanning
	[NotifyPropertyChangedFor(nameof(ScanButtonText))]
	// Поле-основа свойства IsScanning (true — сканирование идёт)
	private bool isScanning;

	// Атрибут: генерирует свойство StatusMessage, которое отображает сообщения-статусы пользователю
	[ObservableProperty]
	// Поле-основа свойства StatusMessage (по умолчанию пустая строка)
	private string statusMessage = string.Empty;

	// Вычисляемое свойство: текст на кнопке зависит от того, идёт ли сканирование
	public string ScanButtonText => IsScanning ? "Остановить" : "Сканировать";

	// Конструктор ViewModel; получает сервис Bluetooth через внедрение зависимостей
	public DevicesScanningViewModel(IBluetoothService bluetoothService)
	{
		// Запоминаем переданный сервис Bluetooth
		_bluetoothService = bluetoothService;
		// Подписываемся на событие обнаружения устройств от сервиса
		_bluetoothService.DeviceDiscovered += OnDeviceDiscovered;
		// Конец конструктора
	}

	// Атрибут: генерирует команду ToggleScanCommand (запуск/остановка сканирования)
	[RelayCommand]
	// Метод, переключающий сканирование: если идёт — остановить, если нет — запустить
	private async Task ToggleScan()
	{
		// Если сканирование уже идёт
		if (IsScanning)
		{
			// То останавливаем его
			await StopScanAsync();
			// Выходим из метода
			return;
		}
		// Конец условия

		// Иначе (сканирование не идёт) сначала проверяем доступ к Bluetooth и права
		if (!await EnsureBluetoothAccessAsync())
		{
			// Если доступа/прав нет — прерываем запуск
			return;
		}
		// Конец условия

		// Очищаем список устройств перед новым сканированием
		Devices.Clear();
		// Помечаем, что сканирование началось
		IsScanning = true;
		// Выводим отладочное сообщение в лог
		System.Diagnostics.Debug.WriteLine($"[BLE] Start scan, state={_bluetoothService.State}");

		// Начало try — пробуем запустить сканирование
		try
		{
			// Запускаем сканирование, передавая токен отмены
			await _bluetoothService.StartScanningAsync(_cts.Token);
		}
		// Ловим любые ошибки при старте сканирования
		catch (Exception ex)
		{
			// Показываем пользователю текст ошибки
			StatusMessage = $"Ошибка сканирования: {ex.Message}";
			// Отмечаем, что сканирование не запустилось
			IsScanning = false;
		}
		// Конец try/catch
	}

	// Атрибут: генерирует команду ConnectCommand (кнопка «Подключиться»)
	[RelayCommand]
	// Метод-заглушка подключения к выбранному устройству
	private async Task Connect()
	{
		// Показываем пользователю, что подключение ещё не реализовано
		StatusMessage = "Подключение ещё не реализовано";
		// Фиктивный await — чтобы метод оставался асинхронным (в будущем здесь будет реальное подключение)
		await Task.CompletedTask;
		// Конец метода Connect
	}

	// Вспомогательный метод: останавливает сканирование и обрабатывает ошибки
	private async Task StopScanAsync()
	{
		// Начало try — пробуем остановить сканирование
		try
		{
			// Вызываем остановку сканирования в сервисе
			await _bluetoothService.StopScanningAsync();
		}
		// Ловим возможные ошибки остановки
		catch (Exception ex)
		{
			// Показываем пользователю сообщение об ошибке
			StatusMessage = $"Ошибка остановки: {ex.Message}";
		}
		// Блок finally выполняется в любом случае
		finally
		{
			// Гарантированно снимаем флаг сканирования
			IsScanning = false;
		}
		// Конец try/catch/finally
	}

	// Метод: проверяет готовность к сканированию (доступность модуля, права, включён ли Bluetooth)
	private async Task<bool> EnsureBluetoothAccessAsync()
	{
		// Если модуль Bluetooth недоступен на устройстве
		if (!_bluetoothService.IsAvailable)
		{
			// Сообщаем пользователю о недоступности Bluetooth
			StatusMessage = "Bluetooth недоступен на этом устройстве";
			// Возвращаем false — запускать нельзя
			return false;
		}
		// Конец условия

		// Запрашиваем необходимые разрешения (геолокация для Android, Bluetooth для Android 12+)
		if (!await RequestPermissionsAsync())
		{
			// Сообщаем, что права не выданы
			StatusMessage = "Нет доступа к Bluetooth. Проверьте разрешения.";
			// Возвращаем false — без прав сканировать нельзя
			return false;
		}
		// Конец условия

		// Дальнейшие проверки применимы только к Android
		if (DeviceInfo.Platform == DevicePlatform.Android)
		{
			// Если на Android Bluetooth в состоянии Unauthorized (запрещён на уровне системы)
			if (_bluetoothService.State == BluetoothState.Unauthorized)
			{
				// Просим пользователя разрешить доступ в настройках
				StatusMessage = "Bluetooth запрещён. Разрешите доступ в настройках и повторите.";
				// Возвращаем false
				return false;
			}
			// Конец условия

			// Если на Android Bluetooth выключен
			if (!_bluetoothService.IsOn)
			{
				// Просим включить Bluetooth
				StatusMessage = "Bluetooth выключен. Включите Bluetooth.";
				// Возвращаем false
				return false;
			}
			// Конец условия
		}
		// Конец платформенного блока

		// Все проверки пройдены — можно сканировать
		return true;
		// Конец метода EnsureBluetoothAccessAsync
	}

	// Метод: запрашивает системные разрешения, нужные для сканирования BLE
	private async Task<bool> RequestPermissionsAsync()
	{
		// Логика запроса прав зависит от платформы
		if (DeviceInfo.Platform == DevicePlatform.Android)
		{
			// Получаем текущий статус разрешения на геолокацию (в фоне)
			var locationStatus = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
			// Если разрешение на геолокацию ещё не выдано
			if (locationStatus != PermissionStatus.Granted)
			{
				// То запрашиваем его у пользователя (для Android < 12 геолокация обязательна для BLE)
				locationStatus = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
			}
			// Конец условия

			// Если разрешение на геолокацию так и не выдали
			if (locationStatus != PermissionStatus.Granted)
			{
				// Возвращаем false — без геолокации BLE-скан на Android не работает
				return false;
			}
			// Конец условия

			// Android 12+ (API 31 и выше) требует отдельное разрешение на Bluetooth
			if (OperatingSystem.IsAndroidVersionAtLeast(31))
			{
				// Получаем текущий статус разрешения на Bluetooth
				var bluetoothStatus = await Permissions.CheckStatusAsync<Permissions.Bluetooth>();
				// Если право на Bluetooth не выдано
				if (bluetoothStatus != PermissionStatus.Granted)
				{
					// Запрашиваем его у пользователя
					bluetoothStatus = await Permissions.RequestAsync<Permissions.Bluetooth>();
				}
				// Конец условия

				// Возвращаем результат: выдано ли право на Bluetooth
				return bluetoothStatus == PermissionStatus.Granted;
			}
			// Конец условия для Android 12+

			// Android старше 12 достаточно только геолокации — доступ есть
			return true;
		}
		// Конец блока Android

		// На остальных платформах (iOS, macOS) дополнительных разрешений не требуется
		return true;
		// Конец метода RequestPermissionsAsync
	}

	// Обработчик события обнаружения устройства из сервиса Bluetooth
	private void OnDeviceDiscovered(object? sender, Models.BleDevice device)
	{
		// Перемещаем работу в поток интерфейса (т.к. событие приходит из фонового потока BLE)
		MainThread.BeginInvokeOnMainThread(() =>
		// Начало лямбда-выражения
		{
			// Ищем устройство с таким же ID в текущем списке
			var existing = Devices.FirstOrDefault(d => d.Id == device.Id);
			// Если устройства в списке ещё нет
			if (existing is null)
			{
				// Добавляем его в коллекцию как новый элемент
				Devices.Add(new DeviceItemViewModel(device));
			}
			// Иначе — устройство уже есть в списке
			else
			{
				// Обновляем его данные (например, RSSI)
				existing.Update(device);
			}
			// Конец условия
			// Конец лямбда-выражения
		});
		// Конец вызова MainThread
	}

	// Метод освобождения ресурсов (реализация IDisposable)
	public void Dispose()
	{
		// Отписываемся от события обнаружения устройств
		_bluetoothService.DeviceDiscovered -= OnDeviceDiscovered;
		// Отменяем активное сканирование
		_cts.Cancel();
		// Освобождаем ресурсы токена
		_cts.Dispose();
		// Конец метода Dispose
	}
	// Конец класса DevicesScanningViewModel
}