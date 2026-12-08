using CoolapkUNO.Helpers;
using System;
using Windows.ApplicationModel.Resources;
using Windows.UI.Core;

namespace CoolapkUNO.ViewModels.BrowserPages
{
    public sealed class BrowserViewModel : ViewModelBase
    {
        private readonly ResourceLoader _loader = ResourceLoader.GetForViewIndependentUse("BrowserPage");

        public bool IsChangeBrowserUA { get; } = SettingsHelper.Get<bool>(SettingsHelper.IsChangeBrowserUA);
        public string Title { get; set => SetProperty(ref field, value); }
        public Uri Uri { get; set => SetProperty(ref field, value); }
        public bool IsLoginPage { get; set => SetProperty(ref field, value); }

        public BrowserViewModel(string url, CoreDispatcher dispatcher) : base(dispatcher)
        {
            if (!url.Contains("://")) { url = $"https://{url}"; }
            Uri = url.TryGetUri();
            IsLoginPage = url == UriHelper.LoginUri;
            Title = _loader.GetString("Title");
        }
    }
}
