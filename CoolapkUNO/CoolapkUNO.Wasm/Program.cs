using Uno.Foundation;
using Windows.UI.Xaml;

namespace CoolapkUNO.Wasm
{
    public static class Program
    {
        private static int Main(string[] args)
        {
            Application.Start(x => _ = new App());
            return 0;
        }
    }
}
