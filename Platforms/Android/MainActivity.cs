// Подключаем пространство имён Android.App с атрибутом Activity
using Android.App;
// Подключаем пространство имён Android.Content.PM (для перечисления ConfigChanges — изменения конфигурации)
using Android.Content.PM;
// Подключаем пространство имён Android.OS (платформенные API Android)
using Android.OS;

// Пространство имён приложения Lesson02
namespace Lesson02;

// Атрибут Activity: SplashTheme — заставка, MainLauncher — точка входа, SingleTop — один экземпляр окна,
// ConfigurationChanges — список изменений конфигурации, при которых активность НЕ пересоздаётся (вращение, размер экрана и т.д.)
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
// Главная активность Android, наследует базовую активность MAUI (пустая — вся логика в App)
public class MainActivity : MauiAppCompatActivity
{
	// Тело класса пустое: конкретная платформенная инициализация не требуется
}