using CoolapkUNO.Common;
using CoolapkUNO.Helpers;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.UI.Core;
using Windows.UI.Xaml;

namespace CoolapkUNO.ViewModels.BrowserPages
{
    public sealed class HTMLViewModel : ViewModelBase
    {
        private readonly Uri uri;

        public string Title { get; private set => SetProperty(ref field, value); }
        public string HTML { get; private set => SetProperty(ref field, value); }

        public string RawHTML
        {
            get;
            private set
            {
                if (field != value)
                {
                    field = value;
                    _ = GetHtmlAsync(value, Title);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public HTMLViewModel(string url, CoreDispatcher dispatcher) : base(dispatcher)
        {
            uri = url.TryGetUri();
            ThemeHelper.UISettingChanged += OnUISettingChanged;
        }

        ~HTMLViewModel()
        {
            ThemeHelper.UISettingChanged -= OnUISettingChanged;
        }

        private void OnUISettingChanged(ApplicationTheme mode)
        {
            switch (mode)
            {
                case ApplicationTheme.Light:
                    _ = GetHtmlAsync(RawHTML, "Light");
                    break;
                case ApplicationTheme.Dark:
                    _ = GetHtmlAsync(RawHTML, "Dark");
                    break;
            }
        }

        public override async Task Refresh(bool reset)
        {
            if (uri != null)
            {
                await LoadHtmlAsync(uri).ConfigureAwait(false);
            }
        }

        private async Task LoadHtmlAsync(Uri uri)
        {
            _ = UIHelper.ShowProgressBarAsync();
            try
            {
                (bool isSucceed, string result) = await RequestHelper.GetStringAsync(uri, NetworkHelper.XMLHttpRequest).ConfigureAwait(false);
                if (isSucceed)
                {
                    JsonElement element = JsonElement.Parse(result);

                    if (element.TryGetProperty("title", out JsonElement title))
                    {
                        Title = title.TryGetString();
                    }

                    if (element.TryGetProperty("html", out JsonElement html))
                    {
                        RawHTML = html.TryGetString();
                    }
                    else if (element.TryGetProperty("description", out JsonElement description))
                    {
                        RawHTML = description.TryGetString();
                    }
                    else
                    {
                        (isSucceed, result) = await RequestHelper.GetStringAsync(uri).ConfigureAwait(false);
                        if (isSucceed && !string.IsNullOrWhiteSpace(result))
                        {
                            //HtmlDocument doc = new HtmlDocument();
                            //doc.LoadHtml(result);
                            //string content = doc.DocumentNode.ChildNodes.FindFirst("html")?.ChildNodes.FindFirst("body")?.InnerHtml;
                            //if (!string.IsNullOrEmpty(content))
                            //{
                            //    RawHTML = content;
                            //    return;
                            //}
                        }
                    }
                }
                RawHTML = "<h1>网络错误</h1>";
            }
            finally
            {
                _ = UIHelper.HideProgressBarAsync();
            }
        }

        public async Task GetHtmlAsync(string html, string title) => await GetHtmlAsync(html, title, ThemeHelper.IsDarkTheme() ? "Dark" : "Light").ConfigureAwait(false);

        public async Task GetHtmlAsync(string html, string title, string theme)
        {
            StorageFile indexFile = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/WebView/HTMLView.html"));
            string index = await FileIO.ReadTextAsync(indexFile);
            HTML = index.Replace("{{RenderTheme}}", theme).Replace("{{Title}}", title).Replace("{{HTMLBody}}", html);
        }
    }
}
