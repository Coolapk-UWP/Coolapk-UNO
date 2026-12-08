using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Windows.Security.ExchangeActiveSyncProvisioning;
using Windows.UI.Xaml.Data;

namespace CoolapkUNO.Models.Network
{
    [Bindable]
    public sealed partial class UserAgent
    {
        public static UserAgent Default
        {
            get
            {
                EasClientDeviceInformation deviceInfo = new();
                OperatingSystem osVersion = Environment.OSVersion;
                return new UserAgent
                {
                    Header = $"Dalvik/2.1.0 (Windows {osVersion.Version.Major}.{osVersion.Version.Minor}; Win{(Environment.Is64BitOperatingSystem ? "64" : "32")}; {RuntimeInformation.OSArchitecture.ToString().ToLower()}; WebView/3.0)",
                    Manufacturer = deviceInfo.SystemManufacturer,
                    ProductName = deviceInfo.SystemProductName,
                    FullProductName = $"{deviceInfo.SystemManufacturer}_{deviceInfo.SystemProductName}".Replace(' ', '_'),
                    OSVersion = osVersion.Version.ToString()
                };
            }
        }

        public string Header { get; set; }
        public string Manufacturer { get; set; }
        public string ProductName { get; set; }
        public string FullProductName { get; set; }
        public string OSVersion { get; set; }

        public static UserAgent Parse(string line)
        {
            UserAgent result = new();
            int index = line.IndexOf("(#Build;");
            if (index != -1)
            {
                result.Header = line[..index].Trim();
                Match match = Regex.Match(line);
                if (match.Success && match.Groups.Count >= 2)
                {
                    string device = match.Groups[1].Value;
                    string[] lines = device.Split(';');
                    if (lines.Length >= 5)
                    {
                        result.Manufacturer = lines[1].Trim();
                        result.ProductName = lines[2].Trim();
                        result.FullProductName = lines[3].Trim();
                        result.OSVersion = lines[4].Trim();
                    }
                }
            }
            return result;
        }

        public override string ToString() => $"{Header} (#Build; {Manufacturer}; {ProductName}; {FullProductName}; {OSVersion})";

        [GeneratedRegex(@"\((#Build; .*?)\)")]
        private static partial Regex Regex { get; }
    }
}
