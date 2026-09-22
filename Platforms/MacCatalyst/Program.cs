// Подключаем пространство имён ObjCRuntime (для взаимодействия с Objective-C)
using ObjCRuntime;
// Подключаем пространство имён UIKit (UIApplication, делегаты приложений Apple)
using UIKit;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Точка входа для платформы macOS (Mac Catalyst)
public class Program
{
	// Это главная точка входа в приложение (комментарий от шаблона)
	static void Main(string[] args)
	{
		// Если вы хотите использовать другой класс делегата приложения вместо "AppDelegate",
		// вы можете указать его здесь (комментарий от шаблона)
		// Запускаем цикл приложения Apple, передавая AppDelegate как делегата
		UIApplication.Main(args, null, typeof(AppDelegate));
		// Конец метода Main
	}
	// Конец класса Program
}