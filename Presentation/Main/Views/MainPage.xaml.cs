using Lesson02.Presentation.Main.ViewModels;

namespace Lesson02.Presentation.Main.Views;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
