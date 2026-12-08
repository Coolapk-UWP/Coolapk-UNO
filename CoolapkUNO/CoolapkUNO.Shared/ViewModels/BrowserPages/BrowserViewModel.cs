using CoolapkUNO.Common;
using CoolapkUNO.Helpers;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Windows.ApplicationModel.Resources;
using Windows.UI.Core;

namespace CoolapkUNO.ViewModels.BrowserPages
{
    public sealed class BrowserViewModel : IViewModel
    {
        private readonly ResourceLoader _loader = ResourceLoader.GetForViewIndependentUse("BrowserPage");

        public CoreDispatcher Dispatcher { get; } = UIHelper.TryGetForCurrentCoreDispatcher();

        public bool IsChangeBrowserUA { get; } = SettingsHelper.Get<bool>(SettingsHelper.IsChangeBrowserUA);
        public string Title { get; set => SetProperty(ref field, value); }
        public Uri Uri { get; set => SetProperty(ref field, value); }
        public bool IsLoginPage { get; set => SetProperty(ref field, value); }

        public event PropertyChangedEventHandler PropertyChanged;

        private async void RaisePropertyChangedEvent([CallerMemberName] string name = null)
        {
            if (name != null)
            {
                await Dispatcher.ResumeForegroundAsync();
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        private void SetProperty<TProperty>(ref TProperty property, TProperty value, [CallerMemberName] string name = null)
        {
            if (!property?.Equals(value) ?? (value != null))
            {
                property = value;
                RaisePropertyChangedEvent(name);
            }
        }

        public BrowserViewModel(string url, CoreDispatcher dispatcher)
        {
            Dispatcher = dispatcher;
            if (!url.Contains("://")) { url = $"https://{url}"; }
            Uri = url.TryGetUri();
            IsLoginPage = url == UriHelper.LoginUri;
            Title = _loader.GetString("Title");
        }

        public Task Refresh(bool reset) => Task.CompletedTask;

        bool IViewModel.IsEqual(IViewModel other) => other is BrowserViewModel model && IsEqual(model);
        public bool IsEqual(BrowserViewModel other) => Uri == other.Uri;
    }
}
