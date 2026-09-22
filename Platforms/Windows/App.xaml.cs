// Подключаем пространство имён Microsoft.UI.Xaml (базовые типы WinUI, включая Application)
using Microsoft.UI.Xaml;

// Чтобы узнать больше о WinUI, структуре проекта WinUI
// и наших шаблонах проектов, смотрите: http://aka.ms/winui-project-info. (комментарий от шаблона)

// Пространство имён Windows-версии приложения
namespace Lesson02.WinUI;

/// <summary>
/// Обеспечивает специфичное для приложения поведение в дополнение к базовому классу Application. (из шаблона)
/// </summary>
// Класс приложения Windows; наследует MauiWinUIApplication — мост между WinUI 3 и MAUI
public partial class App : MauiWinUIApplication
{
	/// <summary>
	/// Инициализирует единственный объект приложения. Это первая строка исполняемого кода
	/// и логический эквивалент main() или WinMain(). (из шаблона)
	/// </summary>
	// Конструктор приложения Windows
	public App()
	{
		// Инициализируем компоненты WinUI, объявленные в App.xaml
		this.InitializeComponent();
		// Конец конструктора
	}

	// Возвращает созданный MauiApp — точку запуска приложения MAUI
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
	// Конец класса App
}