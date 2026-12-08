using CommunityToolkit.WinUI;
using CoolapkUNO.Helpers;
using CoolapkUNO.Models.Network;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using System;
using System.ComponentModel;
using System.Reflection;
using System.Threading.Tasks;
using Uno.Extensions;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Resources;
using Windows.Storage;
using Windows.System.Profile;
using Windows.UI.Xaml;

namespace CoolapkUNO.ViewModels.SettingsPages
{
    [Windows.UI.Xaml.Data.Bindable]
    public sealed class SettingsViewModel : IViewModel
    {
        public static SettingsViewModel Caches { get; set; }

        private readonly ResourceLoader _loader = ResourceLoader.GetForViewIndependentUse("SettingsPage");

        public string Title => _loader.GetString("Title");

        public static string DeviceFamily => AnalyticsInfo.VersionInfo.DeviceFamily.Replace('.', ' ');

        public static string ToolkitVersion => Assembly.GetAssembly(typeof(HsvColor)).GetName().Version.ToString();

        public bool IsLogin
        {
            get => !SettingsHelper.Get<Account>(SettingsHelper.CurrentAccount).IsEmpty;
            set => RaisePropertyChangedEvent();
        }

        public DateTimeOffset UpdateDate
        {
            get => SettingsHelper.Get<DateTimeOffset>(SettingsHelper.UpdateDate);
            set
            {
                if (UpdateDate != value)
                {
                    SettingsHelper.Set(SettingsHelper.UpdateDate, value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public int SelectedTheme
        {
            get => 2 - (int)ThemeHelper.ActualTheme;
            set
            {
                if (SelectedTheme != value)
                {
                    ThemeHelper.RootTheme = (ElementTheme)(2 - value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool IsNoPicsMode
        {
            get => SettingsHelper.Get<bool>(SettingsHelper.IsNoPicsMode);
            set
            {
                if (IsNoPicsMode != value)
                {
                    SettingsHelper.Set(SettingsHelper.IsNoPicsMode, value);
                    ThemeHelper.InvokeNoPicsModeChanged(value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool IsUseMultiWindow
        {
            get => SettingsHelper.Get<bool>(SettingsHelper.IsUseMultiWindow);
            set
            {
                if (IsUseMultiWindow != value)
                {
                    SettingsHelper.Set(SettingsHelper.IsUseMultiWindow, value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool IsDisplayOriginPicture
        {
            get => SettingsHelper.Get<bool>(SettingsHelper.IsDisplayOriginPicture);
            set
            {
                if (IsDisplayOriginPicture != value)
                {
                    SettingsHelper.Set(SettingsHelper.IsDisplayOriginPicture, value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool ShowOtherException
        {
            get => SettingsHelper.Get<bool>(SettingsHelper.ShowOtherException);
            set
            {
                if (ShowOtherException != value)
                {
                    SettingsHelper.Set(SettingsHelper.ShowOtherException, value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool IsCleanCache
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool CheckingUpdate
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public string GotoUpdateTag
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public Visibility GotoUpdateVisibility
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public bool UpdateStateIsOpen
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public string UpdateStateMessage
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public InfoBarSeverity UpdateStateSeverity
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public string UpdateStateTitle
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public string AboutTextBlockText
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    RaisePropertyChangedEvent();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChangedEvent([System.Runtime.CompilerServices.CallerMemberName] string name = null)
        {
            if (name != null) { PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name)); }
        }

        public string VersionTextBlockText
        {
            get
            {
                string ver = $"{Package.Current.Id.Version.Major}.{Package.Current.Id.Version.Minor}.{Package.Current.Id.Version.Build}";
                string name = ResourceLoader.GetForViewIndependentUse().GetString("AppName") ?? "酷安";
                GetAboutTextBlockText();
                return $"{name} v{ver}";
            }
        }

        public SettingsViewModel()
        {
            Caches = this;
            SettingsHelper.LoginChanged += args => IsLogin = args;
        }

        private async void GetAboutTextBlockText()
        {
            string langcode = LanguageHelper.GetPrimaryLanguage();
            Uri dataUri = new($"ms-appx:///Assets/About/About.{langcode}.md");
            StorageFile file = await StorageFile.GetFileFromApplicationUriAsync(dataUri);
            if (file != null)
            {
                try
                {
                    string markdown = await FileIO.ReadTextAsync(file);
                    AboutTextBlockText = markdown;
                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, "GetAboutTextBlockText occurred some error. {message} (0x{hResult:X})", ex.GetMessage(), ex.HResult);
                }
            }
        }

        public void CleanCache()
        {
            IsCleanCache = true;
            //await ImageCacheHelper.CleanCacheAsync();
            IsCleanCache = false;
        }

        public void CheckUpdate()
        {
            CheckingUpdate = true;
            //UpdateInfo info = null;
            //try
            //{
            //    info = await UpdateHelper.CheckUpdateAsync("Coolapk-UWP", "Coolapk-UWP");
            //}
            //catch (Exception ex)
            //{
            //    UpdateStateIsOpen = true;
            //    UpdateStateMessage = ex.Message;
            //    UpdateStateSeverity = InfoBarSeverity.Error;
            //    GotoUpdateVisibility = Visibility.Collapsed;
            //    UpdateStateTitle = _loader.GetString("CheckFailed");
            //    SettingsHelper.LogManager.GetLogger(nameof(SettingsViewModel)).Error(ex.ExceptionToMessage(), ex);
            //}
            //if (info != null)
            //{
            //    if (info.IsExistNewVersion)
            //    {
            //        UpdateStateIsOpen = true;
            //        GotoUpdateTag = info.ReleaseUrl;
            //        GotoUpdateVisibility = Visibility.Visible;
            //        UpdateStateSeverity = InfoBarSeverity.Warning;
            //        UpdateStateTitle = _loader.GetString("FindUpdate");
            //        UpdateStateMessage = $"{VersionTextBlockText} -> {info.TagName}";
            //    }
            //    else
            //    {
            //        UpdateStateIsOpen = true;
            //        GotoUpdateVisibility = Visibility.Collapsed;
            //        UpdateStateSeverity = InfoBarSeverity.Success;
            //        UpdateStateTitle = _loader.GetString("UpToDate");
            //    }
            //}
            UpdateDate = DateTimeOffset.Now;
            CheckingUpdate = false;
        }

        public Task Refresh(bool reset) => throw new NotImplementedException();

        bool IViewModel.IsEqual(IViewModel other) => Equals(other);
    }
}
