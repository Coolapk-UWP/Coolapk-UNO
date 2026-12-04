#if ANDROID
using Android.App;
using Android.Views;

namespace CoolapkUNO
{
    [Activity(
            MainLauncher = true,
            ConfigurationChanges = Uno.UI.ActivityHelper.AllConfigChanges,
            WindowSoftInputMode = SoftInput.AdjustPan | SoftInput.StateHidden
        )]
    public sealed class MainActivity : Windows.UI.Xaml.ApplicationActivity;
}
#endif