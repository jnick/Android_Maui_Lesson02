// Подключаем пространство имён с ViewModel главной страницы (для привязки данных)
using Lesson02.Presentation.Main.ViewModels;

// Пространство имён, содержащее View (страницы) главного экрана
namespace Lesson02.Presentation.Main.Views;

// Главная страница приложения (partial, т.к. часть класса генерируется из XAML)
public partial class MainPage : ContentPage
{
	// Конструктор страницы; принимает ViewModel через зависимость (DI)
	public MainPage(MainViewModel viewModel)
	{
		// Метод, который подгружает и инициализирует элементы интерфейса из MainPage.xaml
		InitializeComponent();
		// Назначаем ViewModel контекстом привязки, чтобы разметка могла обращаться к её командам и свойствам
		BindingContext = viewModel;
		// Конец конструктора
	}
	// Конец класса MainPage
}