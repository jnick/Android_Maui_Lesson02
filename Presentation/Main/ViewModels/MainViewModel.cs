using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lesson02.Presentation.Main.ViewModels;

public partial class MainViewModel : ObservableObject
{
	[ObservableProperty]
	private int count;

	[ObservableProperty]
	private string counterText = "Click me";

	[RelayCommand]
	private void Increment()
	{
		Count++;
		CounterText = Count == 1 ? $"Clicked {Count} time" : $"Clicked {Count} times";
	}
}
