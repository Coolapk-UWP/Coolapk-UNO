using CoolapkUNO.Models;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace CoolapkUNO.Helpers
{
    public static class RequestHelper
    {
        public static async Task<(bool isSucceed, JsonElement result)> GetDataAsync(Uri uri, bool isBackground = false)
        {
            if (uri == null) { return (false, default); }
            DataContainer<JsonElement> results = await NetworkHelper.GetAsync(uri, SourceGenerationContext.Default.DataContainerJsonElement, NetworkHelper.XMLHttpRequest, isBackground).ConfigureAwait(false);
            if (results == null) { return (false, default); }
            else if (!string.IsNullOrEmpty(results.Message))
            {
                _ = UIHelper.ShowMessageAsync(results.Message);
                return (false, results.Data);
            }
            else { return (true, results.Data); }
        }

        public static async Task<(bool isSucceed, string result)> GetStringAsync(Uri uri, string request = "com.coolapk.market", bool isBackground = false)
        {
            if (uri == null) { return (false, null); }
            string results = await NetworkHelper.GetStringAsync(uri, request, isBackground).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(results))
            {
                _ = UIHelper.ShowMessageAsync("加载失败");
                return (false, results);
            }
            else { return (true, results); }
        }

        public static async Task<bool> CheckLoginAsync()
        {
            (bool isSucceed, _) = await GetDataAsync(UriHelper.GetUri(UriType.CheckLoginInfo), true).ConfigureAwait(false);
            return isSucceed;
        }
    }
}
