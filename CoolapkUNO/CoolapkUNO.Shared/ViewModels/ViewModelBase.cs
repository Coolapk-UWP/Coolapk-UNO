using CoolapkUNO.Common;
using CoolapkUNO.Helpers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Windows.UI.Core;

namespace CoolapkUNO.ViewModels
{
    public abstract partial class DispatcherNotifyPropertyChanged(CoreDispatcher dispatcher) : IDispatcherNotifyPropertyChanged
    {
        public CoreDispatcher Dispatcher { get; } = dispatcher ?? UIHelper.TryGetForCurrentCoreDispatcher();

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void PropertyChangedInvoke([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        protected async void RaisePropertyChangedEvent([CallerMemberName] string name = null)
        {
            if (name != null)
            {
                await Dispatcher.ResumeForegroundAsync();
                PropertyChangedInvoke(name);
            }
        }

        protected void SetProperty<TProperty>(ref TProperty property, TProperty value, [CallerMemberName] string name = null)
        {
            if (!property?.Equals(value) ?? (value != null))
            {
                property = value;
                RaisePropertyChangedEvent(name);
            }
        }

        #endregion
    }

    public abstract partial class ViewModelBase(CoreDispatcher dispatcher) : DispatcherNotifyPropertyChanged(dispatcher), IViewModel
    {
        public virtual Task Refresh(bool reset = false) => Task.CompletedTask;
    }

    public closed partial class CachedViewModelBase<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] TSelf> : ViewModelBase where TSelf : CachedViewModelBase<TSelf>
    {
        protected static readonly ConditionalWeakTable<CoreDispatcher, TSelf> _caches = [];

        #region INotifyPropertyChanged

        protected static new void RaisePropertyChangedEvent([CallerMemberName] string name = null)
        {
            if (name != null)
            {
                foreach (KeyValuePair<CoreDispatcher, TSelf> cache in _caches)
                {
                    _ = cache.Key.AwaitableRunAsync(() => cache.Value.PropertyChangedInvoke(name));
                }
            }
        }

        protected new void SetProperty<TProperty>(ref TProperty property, TProperty value, [CallerMemberName] string name = null)
        {
            if (!property?.Equals(value) ?? (value != null))
            {
                property = value;
                RaisePropertyChangedEvent(name);
            }
        }

        protected static void RaisePropertyChangedEvent(params string[] names)
        {
            if (names?.Length > 0)
            {
                foreach (KeyValuePair<CoreDispatcher, TSelf> cache in _caches)
                {
                    _ = cache.Key.AwaitableRunAsync(() => names.ForEach(cache.Value.PropertyChangedInvoke));
                }
            }
        }

        #endregion

        public CachedViewModelBase(CoreDispatcher dispatcher) : base(dispatcher) => _caches.AddOrUpdate(dispatcher, this as TSelf);

        public static bool TryGetCache(CoreDispatcher dispatcher, out TSelf cache) => _caches.TryGetValue(dispatcher, out cache);

        public static TSelf FirstOrDefaultCache() => _caches.FirstOrDefault().Value;
    }
}
