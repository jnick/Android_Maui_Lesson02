// Подключаем пространство имён Microsoft.Extensions.DependencyInjection (для вызова GetService в методах приложения)
using Microsoft.Extensions.DependencyInjection;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Корневой класс приложения MAUI (partial — часть класса генерируется из App.xaml)
public partial class App : Application
{
	// Конструктор приложения
	public App()
	{
		// Инициализирует ресурсы, объявленные в App.xaml (словари стилей и цветов)
		InitializeComponent();
		// Конец конструктора
	}

	// Переопределённый метод: создаёт главное окно приложения
	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Создаём окно с оболочкой навигации AppShell внутри
		return new Window(new AppShell());
		// Конец метода CreateWindow
	}
	// Конец класса App
}