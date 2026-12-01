using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace BTW_avalonia.Android;

[Activity(
    Label = "BTW_avalonia.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}
