using CoolapkUNO.Common;
using CoolapkUNO.Models.Network;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using Uno.Extensions;
using Windows.UI.Xaml;
using Windows.Web.Http;
using Windows.Web.Http.Filters;
using HttpClient = System.Net.Http.HttpClient;
using HttpResponseMessage = System.Net.Http.HttpResponseMessage;

namespace CoolapkUNO.Helpers
{
    public static partial class NetworkHelper
    {
        private static readonly Lock appTokenLock = new();
        private static readonly TimeSpan timeout = TimeSpan.FromTicks(863970000000 / 2);

        private static DateTimeOffset lastUpdate;

        public const string XMLHttpRequest = "XMLHttpRequest";

        public static readonly HttpClientHandler ClientHandler;
        public static readonly HttpClient Client;

        public static TokenCreator TokenCreator { get; private set; }

        static NetworkHelper()
        {
            ClientHandler = new HttpClientHandler
            {
#if !BROWSER
                MaxConnectionsPerServer = 20
#endif
            };
            Client = new HttpClient(ClientHandler);
            ThemeHelper.UISettingChanged += arg => Client.DefaultRequestHeaders.ReplaceDarkMode(arg);
#if WINDOWS_UWP
            SettingsHelper.LoginChanged += arg => UpdateCoolapkCookie();
#endif
            SetRequestHeaders();
        }

        public static void SetRequestHeaders()
        {
            TokenCreator = new TokenCreator(SettingsHelper.Get<TokenVersion>(SettingsHelper.TokenVersion));
            SetRequestHeaders(Client, ClientHandler);
            Client.DefaultRequestHeaders.ReplaceAppToken(true);
        }

        public static void SetRequestHeaders(HttpClient client, HttpClientHandler handler = null)
        {
            HttpRequestHeaders headers = client.DefaultRequestHeaders;

            headers.Clear();
            headers.Add("X-Sdk-Int", "37");
            headers.Add("X-Sdk-Locale", LanguageHelper.GetPrimaryLanguage());
            headers.Add("X-App-Mode", "universal");
            headers.Add("X-App-Channel", "coolapk");
            headers.Add("X-App-Id", "com.coolapk.market");
            headers.Add("X-App-Device", TokenCreator.DeviceCode);
            if (Window.Current != null)
            {
                headers.Add("X-Dark-Mode", ThemeHelper.IsDarkTheme() ? "1" : "0");
            }

            bool isCustomUA = SettingsHelper.Get<bool>(SettingsHelper.IsCustomUA);
            headers.UserAgent.ParseAdd((isCustomUA ? SettingsHelper.Get<UserAgent>(SettingsHelper.CustomUA) : UserAgent.Default).ToString());

            APIVersion version = TokenCreator.APIVersion;
            headers.UserAgent.ParseAdd($" {version}");

#if BROWSER
            Console.WriteLine(headers.UserAgent);
#endif

            headers.Add("X-App-Version", version.Version);
            headers.Add("X-Api-Supported", version.VersionCode.ToString());
            headers.Add("X-App-Code", version.VersionCode.ToString());
            headers.Add("X-Api-Version", version.MajorVersion);

#if WINDOWS_UWP
            handler?.CookieContainer.ReplaceCoolapkCookie();
#endif
        }

        public static void UpdateDeviceInfo(DeviceInfo deviceInfo)
        {
            SettingsHelper.Set(SettingsHelper.DeviceInfo, deviceInfo);
            TokenCreator.UpdateDeviceInfo(deviceInfo);
            SetRequestHeaders();
        }

        public static void UpdateAPIVersion(APIVersions version)
        {
            SettingsHelper.Set(SettingsHelper.APIVersion, version);
            TokenCreator.UpdateAPIVersion(version);
            SetRequestHeaders();
        }

#if WINDOWS_UWP
        public static void UpdateCoolapkCookie() => ClientHandler.CookieContainer.ReplaceCoolapkCookie();

        public static void UpdateCaptchaV2Cookie(string captchaToken)
        {
            using HttpBaseProtocolFilter filter = new();
            HttpCookieManager cookieManager = filter.CookieManager;
            HttpCookie validate = new("validate", ".coolapk.com", "/")
            {
                Value = WebUtility.UrlEncode(captchaToken),
                Expires = DateTimeOffset.MaxValue
            };
            Uri host = new("http://coolapk.com");
            CookieContainer container = ClientHandler.CookieContainer;
            if (container.GetCookies(host)["validate"] is Cookie cookie) { cookie.Expired = true; }
            container.Add(
                new Cookie(
                    validate.Name,
                    validate.Value,
                    validate.Path,
                    validate.Domain));
            cookieManager.SetCookie(validate);
        }
#endif

#if WINDOWS_UWP
        private static HttpCookieCollection GetCoolapkCookies(Uri uri)
        {
            using HttpBaseProtocolFilter filter = new();
            HttpCookieManager cookieManager = filter.CookieManager;
            return cookieManager.GetCookies(uri);
        }
#endif

        private static void ReplaceDarkMode(this HttpRequestHeaders headers, ApplicationTheme theme)
        {
            const string name = "X-Dark-Mode";
            _ = headers.Remove(name);
            headers.Add(name, theme == ApplicationTheme.Dark ? "1" : "0");
        }

        private static void ReplaceAppToken(this HttpRequestHeaders headers, bool forces = false)
        {
            lock (appTokenLock)
            {
                DateTimeOffset now = DateTimeOffset.UtcNow;
                if (forces || now - lastUpdate > timeout)
                {
                    lastUpdate = now;
                    const string name = "X-App-Token";
                    _ = headers.Remove(name);
                    headers.Add(name, TokenCreator.GetToken());
                }
            }
        }

        private static void ReplaceRequested(this HttpRequestHeaders headers, string request)
        {
            const string name = "X-Requested-With";
            _ = headers.Remove(name);
            if (request != null) { headers.Add(name, request); }
        }

#if WINDOWS_UWP
        private static void ReplaceCoolapkCookie(this CookieContainer container)
        {
            Uri host = new("http://coolapk.com");
            container.GetCookies(host).OfType<Cookie>().ForEach(x => x.Expired = true);
            HttpCookieCollection cookies = GetCoolapkCookies(host);
            foreach (HttpCookie cookie in cookies)
            {
                container.Add(
                    new Cookie(
                        cookie.Name,
                        cookie.Value,
                        cookie.Path,
                        cookie.Domain));
            }
        }
#endif
    }

    public static partial class NetworkHelper
    {
        private static readonly Lock requestedLock = new();

        public static async Task<string> PostAsync(Uri uri, HttpContent content, bool isBackground)
        {
            try
            {
                HttpRequestHeaders headers = Client.DefaultRequestHeaders;
                headers.ReplaceAppToken();
                Task<HttpResponseMessage> task;
                lock (requestedLock)
                {
                    headers.ReplaceRequested(XMLHttpRequest);
                    task = Client.PostAsync(uri, content);
                }
                HttpResponseMessage response = await task.ConfigureAwait(false);
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (HttpRequestException e)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(e, "PostAsync occurred some error. {message} (0x{hResult:X})", e.GetMessage(), e.HResult);
                if (!isBackground) { _ = UIHelper.ShowHttpExceptionMessageAsync(e); }
                return null;
            }
            catch (Exception ex)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(ex, "PostAsync occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                return null;
            }
        }

        public static async Task<HttpResponseMessage> GetAsync(Uri uri, string request = XMLHttpRequest, bool isBackground = false)
        {
            try
            {
                HttpRequestHeaders headers = Client.DefaultRequestHeaders;
                headers.ReplaceAppToken();
                Task<HttpResponseMessage> task;
                lock (requestedLock)
                {
                    headers.ReplaceRequested(request);
                    task = Client.GetAsync(uri);
                }
                return await task.ConfigureAwait(false);
            }
            catch (HttpRequestException e)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(e, "GetAsync occurred some error. {message} (0x{hResult:X})", e.GetMessage(), e.HResult);
                if (!isBackground) { _ = UIHelper.ShowHttpExceptionMessageAsync(e); }
                return null;
            }
            catch (Exception ex)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(ex, "GetAsync occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                return null;
            }
        }

        public static async Task<Stream> GetStreamAsync(Uri uri, string request = XMLHttpRequest, bool isBackground = false)
        {
            try
            {
                HttpRequestHeaders headers = Client.DefaultRequestHeaders;
                headers.ReplaceAppToken();
                Task<Stream> task;
                lock (requestedLock)
                {
                    headers.ReplaceRequested(request);
                    task = Client.GetStreamAsync(uri);
                }
                return await task.ConfigureAwait(false);
            }
            catch (HttpRequestException e)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(e, "GetStreamAsync occurred some error. {message} (0x{hResult:X})", e.GetMessage(), e.HResult);
                if (!isBackground) { _ = UIHelper.ShowHttpExceptionMessageAsync(e); }
                return null;
            }
            catch (Exception ex)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(ex, "GetStreamAsync occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                return null;
            }
        }

        public static async Task<string> GetStringAsync(Uri uri, string request = XMLHttpRequest, bool isBackground = false)
        {
            try
            {
                HttpRequestHeaders headers = Client.DefaultRequestHeaders;
                headers.ReplaceAppToken();
                Task<string> task;
                lock (requestedLock)
                {
                    headers.ReplaceRequested(request);
                    task = Client.GetStringAsync(uri);
                }
                return await task.ConfigureAwait(false);
            }
            catch (HttpRequestException e)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(e, "GetStringAsync occurred some error. {message} (0x{hResult:X})", e.GetMessage(), e.HResult);
                if (!isBackground) { _ = UIHelper.ShowHttpExceptionMessageAsync(e); }
                return null;
            }
            catch (Exception ex)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(ex, "GetStringAsync occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                return null;
            }
        }

        public static async Task<TValue> GetAsync<TValue>(Uri uri, JsonTypeInfo<TValue> jsonTypeInfo, string request = XMLHttpRequest, bool isBackground = false)
        {
            try
            {
                HttpRequestHeaders headers = Client.DefaultRequestHeaders;
                headers.ReplaceAppToken();
                Task<TValue> task;
                lock (requestedLock)
                {
                    headers.ReplaceRequested(request);
                    task = Client.GetFromJsonAsync(uri, jsonTypeInfo);
                }
                return await task.ConfigureAwait(false);
            }
            catch (HttpRequestException e)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(e, "GetAsync occurred some error. {message} (0x{hResult:X})", e.GetMessage(), e.HResult);
                if (!isBackground) { _ = UIHelper.ShowHttpExceptionMessageAsync(e); }
                return default;
            }
            catch (Exception ex)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogError(ex, "GetAsync occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                return default;
            }
        }
    }

    public static partial class NetworkHelper
    {
        public static async Task<Uri> ExpandShortUrlAsync(this Uri shortUrl)
        {
            if (shortUrl.Host == "s.click.taobao.com")
            {
                using (HttpClient request = new HttpClient())
                {
                    HttpResponseMessage response = await request.GetAsync(shortUrl).ConfigureAwait(false);
                    string urlA = response.RequestMessage.RequestUri.ToString();
                    string urlB = WebUtility.UrlDecode(urlA);
                    string urlC = urlB.Remove(0, 35);
                    request.DefaultRequestHeaders.Add("referer", urlB);
                    response = await request.GetAsync(urlC).ConfigureAwait(false);
                    return response.RequestMessage.RequestUri;
                }
            }
            else
            {
                using (HttpClientHandler handler = new HttpClientHandler
                {
                    AllowAutoRedirect = false
                })
                using (HttpClient client = new HttpClient(handler))
                {
                    HttpResponseMessage response = await client.GetAsync(shortUrl).ConfigureAwait(false);
                    return response?.Headers.Location ?? shortUrl;
                }
            }
        }

        public static Uri TryGetUri(this string url)
        {
            _ = url.TryGetUri(out Uri uri);
            return uri;
        }

        public static bool TryGetUri(this string url, out Uri uri)
        {
            uri = default;
            if (string.IsNullOrWhiteSpace(url)) { return false; }
            try
            {
                return url.Contains(':')
                    ? Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out uri)
                    : url.FirstOrDefault() == '/'
                        ? Uri.TryCreate(UriHelper.CoolapkUri, url, out uri)
                        : Uri.TryCreate($"https://{url}", UriKind.RelativeOrAbsolute, out uri);
            }
            catch (FormatException ex)
            {
                LogExtensionPoint.Log(typeof(NetworkHelper)).LogWarning(ex, "TryGetUri occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
            }
            return false;
        }
    }
}
