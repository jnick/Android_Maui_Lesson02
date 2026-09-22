// Подключаем пространство имён Foundation (атрибут Register и базовые типы Apple)
using Foundation;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Атрибут Register: регистрирует класс в Objective-C runtime под именем "AppDelegate"
[Register("AppDelegate")]
// Делегат приложения macOS; наследует MauiUIApplicationDelegate — мост между нативным приложением и MAUI
public class AppDelegate : MauiUIApplicationDelegate
{
	// Возвращает созданный MauiApp — точку запуска приложения MAUI
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
	// Конец класса AppDelegate
}