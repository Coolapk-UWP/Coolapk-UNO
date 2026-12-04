using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace CoolapkUNO.Controls
{
    [StyleTypedProperty(Property = StylePropertyName, StyleTargetType = typeof(TitleBarControl))]
    [StyleTypedProperty(Property = ButtonStylePropertyName, StyleTargetType = typeof(TitleBarButton))]
    [StyleTypedProperty(Property = BackButtonStylePropertyName, StyleTargetType = typeof(TitleBarButton))]
    public static class TitleBar
    {
        private const string StylePropertyName = "Style";
        private const string ButtonStylePropertyName = "ButtonStyle";
        private const string BackButtonStylePropertyName = "BackButtonStyle";

        public static ComponentResourceKey HeightKey { get; } = new ComponentResourceKey(typeof(TitleBar), nameof(HeightKey));

        #region Background

        public static readonly DependencyProperty BackgroundProperty =
            DependencyProperty.RegisterAttached(
                "Background",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetBackground(this Window window)
        {
            return (Brush)window.GetValue(BackgroundProperty);
        }

        public static void SetBackground(this Window window, Brush value)
        {
            window.SetValue(BackgroundProperty, value);
        }

        #endregion

        #region Foreground

        public static readonly DependencyProperty ForegroundProperty =
            DependencyProperty.RegisterAttached(
                "Foreground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetForeground(this Window window)
        {
            return (Brush)window.GetValue(ForegroundProperty);
        }

        public static void SetForeground(this Window window, Brush value)
        {
            window.SetValue(ForegroundProperty, value);
        }

        #endregion

        #region InactiveBackground

        public static readonly DependencyProperty InactiveBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "InactiveBackground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetInactiveBackground(this Window window)
        {
            return (Brush)window.GetValue(InactiveBackgroundProperty);
        }

        public static void SetInactiveBackground(this Window window, Brush value)
        {
            window.SetValue(InactiveBackgroundProperty, value);
        }

        #endregion

        #region InactiveForeground

        public static readonly DependencyProperty InactiveForegroundProperty =
            DependencyProperty.RegisterAttached(
                "InactiveForeground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetInactiveForeground(this Window window)
        {
            return (Brush)window.GetValue(InactiveForegroundProperty);
        }

        public static void SetInactiveForeground(this Window window, Brush value)
        {
            window.SetValue(InactiveForegroundProperty, value);
        }

        #endregion

        #region ButtonBackground

        public static readonly DependencyProperty ButtonBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonBackground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonBackground(this Window window)
        {
            return (Brush)window.GetValue(ButtonBackgroundProperty);
        }

        public static void SetButtonBackground(this Window window, Brush value)
        {
            window.SetValue(ButtonBackgroundProperty, value);
        }

        #endregion

        #region ButtonForeground

        public static readonly DependencyProperty ButtonForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonForeground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonForeground(this Window window)
        {
            return (Brush)window.GetValue(ButtonForegroundProperty);
        }

        public static void SetButtonForeground(this Window window, Brush value)
        {
            window.SetValue(ButtonForegroundProperty, value);
        }

        #endregion

        #region ButtonInactiveBackground

        public static readonly DependencyProperty ButtonInactiveBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonInactiveBackground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonInactiveBackground(this Window window)
        {
            return (Brush)window.GetValue(ButtonInactiveBackgroundProperty);
        }

        public static void SetButtonInactiveBackground(this Window window, Brush value)
        {
            window.SetValue(ButtonInactiveBackgroundProperty, value);
        }

        #endregion

        #region ButtonInactiveForeground

        public static readonly DependencyProperty ButtonInactiveForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonInactiveForeground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonInactiveForeground(this Window window)
        {
            return (Brush)window.GetValue(ButtonInactiveForegroundProperty);
        }

        public static void SetButtonInactiveForeground(this Window window, Brush value)
        {
            window.SetValue(ButtonInactiveForegroundProperty, value);
        }

        #endregion

        #region ButtonHoverBackground

        public static readonly DependencyProperty ButtonHoverBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonHoverBackground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonHoverBackground(this Window window)
        {
            return (Brush)window.GetValue(ButtonHoverBackgroundProperty);
        }

        public static void SetButtonHoverBackground(this Window window, Brush value)
        {
            window.SetValue(ButtonHoverBackgroundProperty, value);
        }

        #endregion

        #region ButtonHoverForeground

        public static readonly DependencyProperty ButtonHoverForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonHoverForeground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonHoverForeground(this Window window)
        {
            return (Brush)window.GetValue(ButtonHoverForegroundProperty);
        }

        public static void SetButtonHoverForeground(this Window window, Brush value)
        {
            window.SetValue(ButtonHoverForegroundProperty, value);
        }

        #endregion

        #region ButtonPressedBackground

        public static readonly DependencyProperty ButtonPressedBackgroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonPressedBackground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonPressedBackground(this Window window)
        {
            return (Brush)window.GetValue(ButtonPressedBackgroundProperty);
        }

        public static void SetButtonPressedBackground(this Window window, Brush value)
        {
            window.SetValue(ButtonPressedBackgroundProperty, value);
        }

        #endregion

        #region ButtonPressedForeground

        public static readonly DependencyProperty ButtonPressedForegroundProperty =
            DependencyProperty.RegisterAttached(
                "ButtonPressedForeground",
                typeof(Brush),
                typeof(TitleBar));

        public static Brush GetButtonPressedForeground(this Window window)
        {
            return (Brush)window.GetValue(ButtonPressedForegroundProperty);
        }

        public static void SetButtonPressedForeground(this Window window, Brush value)
        {
            window.SetValue(ButtonPressedForegroundProperty, value);
        }

        #endregion

        #region Style

        public static readonly DependencyProperty StyleProperty =
            DependencyProperty.RegisterAttached(
                StylePropertyName,
                typeof(Style),
                typeof(TitleBar));

        public static Style GetStyle(this Window window)
        {
            return (Style)window.GetValue(StyleProperty);
        }

        public static void SetStyle(this Window window, Style value)
        {
            window.SetValue(StyleProperty, value);
        }

        #endregion

        #region IsIconVisible

        public static readonly DependencyProperty IsIconVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsIconVisible",
                typeof(bool),
                typeof(TitleBar),
                new PropertyMetadata(false));

        public static bool GetIsIconVisible(this Window window)
        {
            return (bool)window.GetValue(IsIconVisibleProperty);
        }

        public static void SetIsIconVisible(this Window window, bool value)
        {
            window.SetValue(IsIconVisibleProperty, value);
        }

        #endregion

        #region IsBackButtonVisible

        public static readonly DependencyProperty IsBackButtonVisibleProperty =
            DependencyProperty.RegisterAttached(
                "IsBackButtonVisible",
                typeof(bool),
                typeof(TitleBar));

        public static bool GetIsBackButtonVisible(this Window window)
        {
            return (bool)window.GetValue(IsBackButtonVisibleProperty);
        }

        public static void SetIsBackButtonVisible(this Window window, bool value)
        {
            window.SetValue(IsBackButtonVisibleProperty, value);
        }

        #endregion

        #region IsBackEnabled

        /// <summary>
        /// Identifies the IsBackEnabled attached property.
        /// </summary>
        public static readonly DependencyProperty IsBackEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsBackEnabled",
                typeof(bool),
                typeof(TitleBar),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets a value that indicates whether the back button is enabled or disabled.
        /// </summary>
        /// <param name="window">The element from which to read the property value.</param>
        /// <returns>true if the back button is enabled; otherwise, false. The default is true.</returns>
        public static bool GetIsBackEnabled(this Window window)
        {
            return (bool)window.GetValue(IsBackEnabledProperty);
        }

        /// <summary>
        /// Sets a value that indicates whether the back button is enabled or disabled.
        /// </summary>
        /// <param name="window">The element on which to set the attached property.</param>
        /// <param name="value">The property value to set.</param>
        public static void SetIsBackEnabled(this Window window, bool value)
        {
            window.SetValue(IsBackEnabledProperty, value);
        }

        #endregion

        #region BackButtonCommand

        public static readonly DependencyProperty BackButtonCommandProperty =
            DependencyProperty.RegisterAttached(
                "BackButtonCommand",
                typeof(ICommand),
                typeof(TitleBar));

        public static ICommand GetBackButtonCommand(this Window window)
        {
            return (ICommand)window.GetValue(BackButtonCommandProperty);
        }

        public static void SetBackButtonCommand(this Window window, ICommand value)
        {
            window.SetValue(BackButtonCommandProperty, value);
        }

        #endregion

        #region BackButtonCommandParameter

        public static readonly DependencyProperty BackButtonCommandParameterProperty =
            DependencyProperty.RegisterAttached(
                "BackButtonCommandParameter",
                typeof(object),
                typeof(TitleBar));

        public static object GetBackButtonCommandParameter(this Window window)
        {
            return window.GetValue(BackButtonCommandParameterProperty);
        }

        public static void SetBackButtonCommandParameter(this Window window, object value)
        {
            window.SetValue(BackButtonCommandParameterProperty, value);
        }

        #endregion

        #region BackButtonCommandTarget

        public static readonly DependencyProperty BackButtonCommandTargetProperty =
            DependencyProperty.RegisterAttached(
                "BackButtonCommandTarget",
                typeof(IInputElement),
                typeof(TitleBar));

        public static IInputElement GetBackButtonCommandTarget(this Window window)
        {
            return (IInputElement)window.GetValue(BackButtonCommandTargetProperty);
        }

        public static void SetBackButtonCommandTarget(this Window window, IInputElement value)
        {
            window.SetValue(BackButtonCommandTargetProperty, value);
        }

        #endregion

        #region BackButtonStyle

        public static readonly DependencyProperty BackButtonStyleProperty =
            DependencyProperty.RegisterAttached(
                BackButtonStylePropertyName,
                typeof(Style),
                typeof(TitleBar));

        public static Style GetBackButtonStyle(this Window window)
        {
            return (Style)window.GetValue(BackButtonStyleProperty);
        }

        public static void SetBackButtonStyle(this Window window, Style value)
        {
            window.SetValue(BackButtonStyleProperty, value);
        }

        #endregion

        #region ExtendViewIntoTitleBar

        public static readonly DependencyProperty ExtendViewIntoTitleBarProperty =
            DependencyProperty.RegisterAttached(
                "ExtendViewIntoTitleBar",
                typeof(bool),
                typeof(TitleBar),
                new PropertyMetadata(false));

        public static bool GetExtendViewIntoTitleBar(this Window window)
        {
            return (bool)window.GetValue(ExtendViewIntoTitleBarProperty);
        }

        public static void SetExtendViewIntoTitleBar(this Window window, bool value)
        {
            window.SetValue(ExtendViewIntoTitleBarProperty, value);
        }

        #endregion

        #region SystemOverlayLeftInset

        internal static readonly DependencyPropertyKey SystemOverlayLeftInsetPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "SystemOverlayLeftInset",
                typeof(double),
                typeof(TitleBar),
                new PropertyMetadata(0d));

        public static readonly DependencyProperty SystemOverlayLeftInsetProperty =
            SystemOverlayLeftInsetPropertyKey.DependencyProperty;

        public static double GetSystemOverlayLeftInset(this Window window)
        {
            return (double)window.GetValue(SystemOverlayLeftInsetProperty);
        }

        internal static void SetSystemOverlayLeftInset(this Window window, double value)
        {
            window.SetValue(SystemOverlayLeftInsetPropertyKey, value);
        }

        #endregion

        #region SystemOverlayRightInset

        internal static readonly DependencyPropertyKey SystemOverlayRightInsetPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "SystemOverlayRightInset",
                typeof(double),
                typeof(TitleBar),
                new PropertyMetadata(0d));

        public static readonly DependencyProperty SystemOverlayRightInsetProperty =
            SystemOverlayRightInsetPropertyKey.DependencyProperty;

        public static double GetSystemOverlayRightInset(this Window window)
        {
            return (double)window.GetValue(SystemOverlayRightInsetProperty);
        }

        internal static void SetSystemOverlayRightInset(this Window window, double value)
        {
            window.SetValue(SystemOverlayRightInsetPropertyKey, value);
        }

        #endregion

        #region Height

        internal static readonly DependencyPropertyKey HeightPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "Height",
                typeof(double),
                typeof(TitleBar),
                new PropertyMetadata(32d));

        public static readonly DependencyProperty HeightProperty =
            HeightPropertyKey.DependencyProperty;

        public static double GetHeight(this Window window)
        {
            return (double)window.GetValue(HeightProperty);
        }

        internal static void SetHeight(this Window window, double value)
        {
            window.SetValue(HeightPropertyKey, value);
        }

        #endregion

        #region BackRequested

        /// <summary>
        /// Identifies the BackRequested routed event.
        /// </summary>
        public static readonly RoutedEvent BackRequestedEvent =
            EventManager.RegisterRoutedEvent(
                "BackRequested",
                RoutingStrategy.Bubble,
                typeof(EventHandler<BackRequestedEventArgs>),
                typeof(TitleBar));

        public static void AddBackRequestedHandler(this Window window, EventHandler<BackRequestedEventArgs> handler)
        {
            window.AddHandler(BackRequestedEvent, handler);
        }

        public static void RemoveBackRequestedHandler(this Window window, EventHandler<BackRequestedEventArgs> handler)
        {
            window.RemoveHandler(BackRequestedEvent, handler);
        }

        internal static void RaiseBackRequested(this Window window)
        {
            window.RaiseEvent(new BackRequestedEventArgs(window));
        }

        #endregion
    }
}
