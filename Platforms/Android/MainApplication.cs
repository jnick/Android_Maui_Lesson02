// Подключаем пространство имён Android.App с атрибутом Application
using Android.App;
// Подключаем пространство имён Android.Runtime (для типа IntPtr и перечисления JniHandleOwnership)
using Android.Runtime;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Атрибут: помечает класс как класс приложения Android
[Application]
// Класс приложения Android; наследует MauiApplication — мост между Android Application и MAUI
public class MainApplication : MauiApplication
{
	// Конструктор, который Android/Java вызывает при старте (handle — указатель на JVM-объект)
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		// Передаём параметры в базовый класс MauiApplication
		: base(handle, ownership)
	{
		// Тело конструктора пустое
	}

	// Возвращает созданный MauiApp — точку запуска «управляемой» части приложения
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
	// Конец класса MainApplication
}