using CoolapkUNO.Helpers;
using CoolapkUNO.Models.Network;
using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Data;

// https://go.microsoft.com/fwlink/?LinkId=234238 上介绍了“内容对话框”项模板

namespace CoolapkUNO.Controls.Dialogs
{
    public sealed partial class APIVersionDialog : ContentDialog
    {
        internal APIVersion APIVersion { get; set; }

        public APIVersionDialog(string line)
        {
            InitializeComponent();
            APIVersion = APIVersion.Parse(line);
        }

        private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
        {
            if (args.Result == ContentDialogResult.Primary)
            {
                SettingsHelper.Set(SettingsHelper.CustomAPI, APIVersion);
                NetworkHelper.SetRequestHeaders();
            }
        }

        private async void MenuFlyoutItem_Click(object sender, RoutedEventArgs e)
        {
            _ = UIHelper.ShowProgressBarAsync();
            //if (await APIVersion.GetLatestAsync() is APIVersion version)
            //{
            //    APIVersion = version;
            //}
            _ = UIHelper.HideProgressBarAsync();
        }
    }

    public sealed partial class Int32ToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            int result;
            switch (value)
            {
                case null:
                    result = 0;
                    break;
                case string str:
                    _ = int.TryParse(str, out result);
                    break;
                default:
                    result = System.Convert.ToInt32(value);
                    break;
            }
            return result;
        }
    }
}
