using CoolapkUNO.Common;
using CoolapkUNO.Models;
using CoolapkUNO.Models.Feeds;
using CoolapkUNO.Models.Network;
using Microsoft.Extensions.Logging;
using Microsoft.Toolkit.Uwp.Helpers;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using Uno.Extensions;
using Windows.UI.Xaml;
using Windows.Web.Http;
using Windows.Web.Http.Filters;
using IObjectSerializer = Microsoft.Toolkit.Helpers.IObjectSerializer;

namespace CoolapkUNO.Helpers
{
    internal static partial class SettingsHelper
    {
        public const string TileUrl = nameof(TileUrl);
        public const string CustomUA = nameof(CustomUA);
        public const string IsUseAPI2 = nameof(IsUseAPI2);
        public const string CustomAPI = nameof(CustomAPI);
        public const string IsFullLoad = nameof(IsFullLoad);
        public const string IsFirstRun = nameof(IsFirstRun);
        public const string IsCustomUA = nameof(IsCustomUA);
        public const string APIVersion = nameof(APIVersion);
        public const string DeviceInfo = nameof(DeviceInfo);
        public const string UpdateDate = nameof(UpdateDate);
        public const string IsNoPicsMode = nameof(IsNoPicsMode);
        public const string TokenVersion = nameof(TokenVersion);
        public const string CurrentAccount = nameof(CurrentAccount);
        public const string IsUseCompositor = nameof(IsUseCompositor);
        public const string CurrentLanguage = nameof(CurrentLanguage);
        public const string IsUseMultiWindow = nameof(IsUseMultiWindow);
        public const string SelectedAppTheme = nameof(SelectedAppTheme);
        public const string IsChangeBrowserUA = nameof(IsChangeBrowserUA);
        public const string ShowOtherException = nameof(ShowOtherException);
        public const string SemaphoreSlimCount = nameof(SemaphoreSlimCount);
        public const string IsDisplayOriginPicture = nameof(IsDisplayOriginPicture);
        public const string CheckUpdateWhenLaunching = nameof(CheckUpdateWhenLaunching);

        public static Type Get<Type>(string key) => LocalObject.Read<Type>(key);
        public static void Set<Type>(string key, Type value) => LocalObject.Save(key, value);
        public static void SetFile<Type>(string key, Type value) => LocalObject.CreateFileAsync(key, value);
        public static async Task<Type> GetFile<Type>(string key) => await LocalObject.ReadFileAsync<Type>(key);

        public static void SetDefaultSettings()
        {
            if (!LocalObject.KeyExists(TileUrl))
            {
                LocalObject.Save(TileUrl, "https://api.coolapk.com/v6/page/dataList?url=V9_HOME_TAB_FOLLOW&type=circle");
            }
            if (!LocalObject.KeyExists(CustomUA))
            {
                LocalObject.Save(CustomUA, UserAgent.Default);
            }
            if (!LocalObject.KeyExists(IsUseAPI2))
            {
                LocalObject.Save(IsUseAPI2, true);
            }
            if (!LocalObject.KeyExists(CustomAPI))
            {
                LocalObject.Save(CustomAPI, new APIVersion("9.2.2", 1905301));
            }
            if (!LocalObject.KeyExists(IsFullLoad))
            {
                LocalObject.Save(IsFullLoad, true);
            }
            if (!LocalObject.KeyExists(IsFirstRun))
            {
                LocalObject.Save(IsFirstRun, true);
            }
            if (!LocalObject.KeyExists(IsCustomUA))
            {
                LocalObject.Save(IsCustomUA, false);
            }
            if (!LocalObject.KeyExists(APIVersion))
            {
                LocalObject.Save(APIVersion, APIVersions.V16);
            }
            if (!LocalObject.KeyExists(DeviceInfo))
            {
                LocalObject.Save(DeviceInfo, Models.Network.DeviceInfo.Default);
            }
            if (!LocalObject.KeyExists(UpdateDate))
            {
                LocalObject.Save(UpdateDate, new DateTimeOffset());
            }
            if (!LocalObject.KeyExists(IsNoPicsMode))
            {
                LocalObject.Save(IsNoPicsMode, false);
            }
            if (!LocalObject.KeyExists(TokenVersion))
            {
                LocalObject.Save(TokenVersion, Common.TokenVersion.TokenV3);
            }
            if (!LocalObject.KeyExists(CurrentAccount))
            {
                LocalObject.Save(CurrentAccount, new Account());
            }
            if (!LocalObject.KeyExists(IsUseCompositor))
            {
                LocalObject.Save(IsUseCompositor, true);
            }
            if (!LocalObject.KeyExists(CurrentLanguage))
            {
                LocalObject.Save(CurrentLanguage, LanguageHelper.AutoLanguageCode);
            }
            if (!LocalObject.KeyExists(IsUseMultiWindow))
            {
                LocalObject.Save(IsUseMultiWindow, true);
            }
            if (!LocalObject.KeyExists(SelectedAppTheme))
            {
                LocalObject.Save(SelectedAppTheme, ElementTheme.Default);
            }
            if (!LocalObject.KeyExists(IsChangeBrowserUA))
            {
                LocalObject.Save(IsChangeBrowserUA, false);
            }
            if (!LocalObject.KeyExists(ShowOtherException))
            {
                LocalObject.Save(ShowOtherException, true);
            }
            if (!LocalObject.KeyExists(SemaphoreSlimCount))
            {
                LocalObject.Save(SemaphoreSlimCount, Environment.ProcessorCount);
            }
            if (!LocalObject.KeyExists(IsDisplayOriginPicture))
            {
                LocalObject.Save(IsDisplayOriginPicture, false);
            }
            if (!LocalObject.KeyExists(CheckUpdateWhenLaunching))
            {
                LocalObject.Save(CheckUpdateWhenLaunching, true);
            }
        }
    }

    internal static partial class SettingsHelper
    {
        public static readonly ApplicationDataStorageHelper LocalObject = ApplicationDataStorageHelper.GetCurrent(new SystemTextJsonObjectSerializer());

        #region LoginChanged

        private static readonly WeakEvent<bool> actions = [];

        public static event Action<bool> LoginChanged
        {
            add => actions.Add(value);
            remove => actions.Remove(value);
        }

        public static void InvokeLoginChanged(bool args) => actions?.Invoke(args);

        #endregion

        static SettingsHelper()
        {
            SetDefaultSettings();
            SetLoginCookie();
        }

        private static void SetLoginCookie()
        {
            Account account = Get<Account>(CurrentAccount);
            if (!account.IsEmpty)
            {
                try
                {
#if WINDOWS_UWP
                    using HttpBaseProtocolFilter filter = new();
                    HttpCookieManager cookieManager = filter.CookieManager;
                    HttpCookie uid = new("uid", ".coolapk.com", "/");
                    HttpCookie username = new("username", ".coolapk.com", "/");
                    HttpCookie token = new("token", ".coolapk.com", "/");
                    (uid.Value, username.Value, token.Value) = account;
                    uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                    cookieManager.SetCookie(uid);
                    cookieManager.SetCookie(username);
                    cookieManager.SetCookie(token);
#elif BROWSER
                    Uno.Web.Http.CookieManager cookieManager = Uno.Web.Http.CookieManager.GetDefault();
                    Uno.Web.Http.SetCookieRequest uid = new(new Uno.Web.Http.Cookie("uid", account.UID));
                    Uno.Web.Http.SetCookieRequest username = new(new Uno.Web.Http.Cookie("username", account.UserName));
                    Uno.Web.Http.SetCookieRequest token = new(new Uno.Web.Http.Cookie("token", account.Token));
                    uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                    cookieManager.SetCookie(uid);
                    cookieManager.SetCookie(username);
                    cookieManager.SetCookie(token);
#endif
                }
                catch (Exception ex)
                {
                    LogExtensionPoint.Log(typeof(SettingsHelper)).LogError(ex, "SetLoginCookie occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                    if (!CheckLogin(out Account current) || current != account) { return; }
                }
                InvokeLoginChanged(true);
            }
        }

        public static async Task<bool> LoginAsync()
        {
            Account account = new();
#if WINDOWS_UWP
            using HttpBaseProtocolFilter filter = new();
            HttpCookieManager cookieManager = filter.CookieManager;
            foreach (HttpCookie item in cookieManager.GetCookies(UriHelper.CoolapkUri))
            {
                switch (item.Name)
                {
                    case "uid":
                        account.UID = item.Value;
                        break;
                    case "username":
                        account.UserName = item.Value;
                        break;
                    case "token":
                        account.Token = item.Value;
                        break;
                    default:
                        break;
                }
            }
#elif BROWSER
            Uno.Web.Http.CookieManager cookieManager = Uno.Web.Http.CookieManager.GetDefault();
            foreach (Uno.Web.Http.Cookie item in cookieManager.GetCookies())
            {
                switch (item.Name)
                {
                    case "uid":
                        account.UID = item.Value;
                        break;
                    case "username":
                        account.UserName = item.Value;
                        break;
                    case "token":
                        account.Token = item.Value;
                        break;
                    default:
                        break;
                }
            }
#endif
            if (account.IsEmpty || !await RequestHelper.CheckLoginAsync().ConfigureAwait(false))
            {
                Logout();
                return false;
            }
            else
            {
                Set(CurrentAccount, account);
                InvokeLoginChanged(true);
                return true;
            }
        }

        public static async Task<bool> LoginAsync(Account account)
        {
            if (!account.IsEmpty)
            {
#if WINDOWS_UWP
                using (HttpBaseProtocolFilter filter = new())
                {
                    HttpCookieManager cookieManager = filter.CookieManager;
                    HttpCookie uid = new("uid", ".coolapk.com", "/");
                    HttpCookie username = new("username", ".coolapk.com", "/");
                    HttpCookie token = new("token", ".coolapk.com", "/");
                    (uid.Value, username.Value, token.Value) = account;
                    uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                    cookieManager.SetCookie(uid);
                    cookieManager.SetCookie(username);
                    cookieManager.SetCookie(token);
                }
#elif BROWSER
                Uno.Web.Http.CookieManager cookieManager = Uno.Web.Http.CookieManager.GetDefault();
                Uno.Web.Http.SetCookieRequest uid = new(new Uno.Web.Http.Cookie("uid", account.UID));
                Uno.Web.Http.SetCookieRequest username = new(new Uno.Web.Http.Cookie("username", account.UserName));
                Uno.Web.Http.SetCookieRequest token = new(new Uno.Web.Http.Cookie("token", account.Token));
                uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                cookieManager.SetCookie(uid);
                cookieManager.SetCookie(username);
                cookieManager.SetCookie(token);
#endif
                if (await RequestHelper.CheckLoginAsync().ConfigureAwait(false))
                {
                    Set(CurrentAccount, account);
                    InvokeLoginChanged(true);
                    return true;
                }
                else
                {
                    Logout();
                    return false;
                }
            }
            return false;
        }

        public static bool CheckLogin(out Account account)
        {
            account = new Account();
#if WINDOWS_UWP
            using HttpBaseProtocolFilter filter = new();
            HttpCookieManager cookieManager = filter.CookieManager;
            foreach (HttpCookie item in cookieManager.GetCookies(UriHelper.CoolapkUri))
            {
                switch (item.Name)
                {
                    case "uid":
                        account.UID = item.Value;
                        break;
                    case "username":
                        account.UserName = item.Value;
                        break;
                    case "token":
                        account.Token = item.Value;
                        break;
                    default:
                        break;
                }
            }
#elif BROWSER
            Uno.Web.Http.CookieManager cookieManager = Uno.Web.Http.CookieManager.GetDefault();
            foreach (Uno.Web.Http.Cookie item in cookieManager.GetCookies())
            {
                switch (item.Name)
                {
                    case "uid":
                        account.UID = item.Value;
                        break;
                    case "username":
                        account.UserName = item.Value;
                        break;
                    case "token":
                        account.Token = item.Value;
                        break;
                    default:
                        break;
                }
            }
#endif
            return !account.IsEmpty;
        }

        public static async Task<bool> CheckLoginAsync() => CheckLogin(out _) && await RequestHelper.CheckLoginAsync().ConfigureAwait(false);

        public static void Logout()
        {
#if WINDOWS_UWP
            using (HttpBaseProtocolFilter filter = new())
            {
                HttpCookieManager cookieManager = filter.CookieManager;
                foreach (HttpCookie item in cookieManager.GetCookies(UriHelper.Base2Uri))
                {
                    if (item.Name != "validate")
                    {
                        cookieManager.DeleteCookie(item);
                    }
                }
            }
#elif BROWSER
            Uno.Web.Http.CookieManager cookieManager = Uno.Web.Http.CookieManager.GetDefault();
            foreach (Uno.Web.Http.Cookie item in cookieManager.GetCookies())
            {
                if (item.Name != "validate")
                {
                    cookieManager.DeleteCookie(item.Name);
                }
            }
#endif
            Set(CurrentAccount, new Account());
            InvokeLoginChanged(false);
        }

        public static async Task ClearAsync()
        {
            LocalObject.Clear();
            SetDefaultSettings();
            Logout();
        }
    }

    public class SystemTextJsonObjectSerializer : IObjectSerializer
    {
        public string Serialize<T>(T value) => value switch
        {
            int => JsonSerializer.Serialize(value, SourceGenerationContext.Default.Int32),
            bool => JsonSerializer.Serialize(value, SourceGenerationContext.Default.Boolean),
            string => JsonSerializer.Serialize(value, SourceGenerationContext.Default.String),
            Account => JsonSerializer.Serialize(value, SourceGenerationContext.Default.Account),
            UserAgent => JsonSerializer.Serialize(value, SourceGenerationContext.Default.UserAgent),
            APIVersion => JsonSerializer.Serialize(value, SourceGenerationContext.Default.APIVersion),
            DeviceInfo => JsonSerializer.Serialize(value, SourceGenerationContext.Default.DeviceInfo),
            APIVersions => JsonSerializer.Serialize(value, SourceGenerationContext.Default.APIVersions),
            TokenVersion => JsonSerializer.Serialize(value, SourceGenerationContext.Default.TokenVersion),
            ElementTheme => JsonSerializer.Serialize(value, SourceGenerationContext.Default.ElementTheme),
            DateTimeOffset => JsonSerializer.Serialize(value, SourceGenerationContext.Default.DateTimeOffset),
            _ => JsonSerializer.Serialize(value, typeof(T), SourceGenerationContext.Default)
        };

        public T Deserialize<T>([StringSyntax(StringSyntaxAttribute.Json)] string value)
        {
            if (string.IsNullOrEmpty(value)) { return default; }
            Type type = typeof(T);
            return type == typeof(int) ? Deserialize(value, SourceGenerationContext.Default.Int32)
                : type == typeof(bool) ? Deserialize(value, SourceGenerationContext.Default.Boolean)
                : type == typeof(string) ? Deserialize(value, SourceGenerationContext.Default.String)
                : type == typeof(Account) ? Deserialize(value, SourceGenerationContext.Default.Account)
                : type == typeof(UserAgent) ? Deserialize(value, SourceGenerationContext.Default.UserAgent)
                : type == typeof(APIVersion) ? Deserialize(value, SourceGenerationContext.Default.APIVersion)
                : type == typeof(DeviceInfo) ? Deserialize(value, SourceGenerationContext.Default.DeviceInfo)
                : type == typeof(APIVersions) ? Deserialize(value, SourceGenerationContext.Default.APIVersions)
                : type == typeof(TokenVersion) ? Deserialize(value, SourceGenerationContext.Default.TokenVersion)
                : type == typeof(ElementTheme) ? Deserialize(value, SourceGenerationContext.Default.ElementTheme)
                : type == typeof(DateTimeOffset) ? Deserialize(value, SourceGenerationContext.Default.DateTimeOffset)
                : JsonSerializer.Deserialize(value, type, SourceGenerationContext.Default) is T result ? result : default;
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static T Deserialize<TValue>([StringSyntax(StringSyntaxAttribute.Json)] string json, JsonTypeInfo<TValue> jsonTypeInfo)
            {
                TValue value = JsonSerializer.Deserialize(json, jsonTypeInfo);
                return Unsafe.As<TValue, T>(ref value);
            }
        }
    }

    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(bool))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(Account))]
    [JsonSerializable(typeof(UserAgent))]
    [JsonSerializable(typeof(APIVersion))]
    [JsonSerializable(typeof(DeviceInfo))]
    [JsonSerializable(typeof(APIVersions))]
    [JsonSerializable(typeof(TokenVersion))]
    [JsonSerializable(typeof(ElementTheme))]
    [JsonSerializable(typeof(DateTimeOffset))]
    [JsonSerializable(typeof(FeedModel))]
    [JsonSerializable(typeof(DataContainer<JsonElement>))]
    public partial class SourceGenerationContext : JsonSerializerContext;
}
