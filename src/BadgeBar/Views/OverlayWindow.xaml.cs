using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BadgeBar.Core.Geometry;
using BadgeBar.Core.Native;
using BadgeBar.ViewModels;

namespace BadgeBar.Views;

/// <summary>
/// The floating bar. Code here only drives animations and Win32 placement; state lives in <see cref="BarViewModel"/>.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "WPF view; behaviour is in the view models, animations are verified visually.")]
public partial class OverlayWindow : Window
{
    private const double SlideDistance = 10;
    private static readonly Duration ShowHideDuration = new(TimeSpan.FromMilliseconds(150));
    private static readonly Duration DimDuration = new(TimeSpan.FromSeconds(1.5));
    private static readonly Duration UndimDuration = new(TimeSpan.FromMilliseconds(300));

    private readonly BarViewModel _viewModel;
    private readonly IOverlayWindowNative _native;
    private nint _handle;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverlayWindow"/> class.
    /// </summary>
    /// <param name="viewModel">The bar's view model.</param>
    /// <param name="menu">The right-click menu's view model.</param>
    /// <param name="native">Win32 operations on this window.</param>
    public OverlayWindow(BarViewModel viewModel, BarMenuViewModel menu, IOverlayWindowNative native)
    {
        _viewModel = viewModel;
        _native = native;

        InitializeComponent();
        DataContext = viewModel;
        Bar.ContextMenu.DataContext = menu;

        SizeChanged += (_, _) => ReportSize();
        DpiChanged += (_, _) => ReportSize();
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    /// <summary>
    /// Creates the native window and applies the no-activate tool-window styles without showing it.
    /// </summary>
    public void Initialize()
    {
        _handle = new WindowInteropHelper(this).EnsureHandle();
        _native.ApplyOverlayStyles(_handle);
        if (_viewModel.IsBarVisible)
        {
            ShowBar();
        }
    }

    private static Vector SlideFrom(ScreenEdge edge) => edge switch
    {
        ScreenEdge.Top => new Vector(0, -SlideDistance),
        ScreenEdge.Left => new Vector(-SlideDistance, 0),
        ScreenEdge.Right => new Vector(SlideDistance, 0),
        _ => new Vector(0, SlideDistance),
    };

    private static void Animate(IAnimatable target, DependencyProperty property, double to, Duration duration, Action? completed = null)
    {
        var animation = new DoubleAnimation(to, duration) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
        if (completed is not null)
        {
            animation.Completed += (_, _) => completed();
        }

        target.BeginAnimation(property, animation);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(BarViewModel.IsBarVisible):
                if (_viewModel.IsBarVisible)
                {
                    ShowBar();
                }
                else
                {
                    HideBar();
                }

                break;

            case nameof(BarViewModel.WindowPosition):
                MoveToPosition();
                break;

            case nameof(BarViewModel.IsDimmed):
                Animate(Bar, OpacityProperty, _viewModel.IsDimmed ? _viewModel.DimmedOpacity : 1, _viewModel.IsDimmed ? DimDuration : UndimDuration);
                break;
        }
    }

    private void ShowBar()
    {
        if (!IsVisible)
        {
            Show();
        }

        ReportSize();
        var from = SlideFrom(_viewModel.Edge);
        RootSlide.X = from.X;
        RootSlide.Y = from.Y;
        Animate(Root, OpacityProperty, 1, ShowHideDuration);
        Animate(RootSlide, TranslateTransform.XProperty, 0, ShowHideDuration);
        Animate(RootSlide, TranslateTransform.YProperty, 0, ShowHideDuration);
    }

    private void HideBar()
    {
        var to = SlideFrom(_viewModel.Edge);
        Animate(RootSlide, TranslateTransform.XProperty, to.X, ShowHideDuration);
        Animate(RootSlide, TranslateTransform.YProperty, to.Y, ShowHideDuration);
        Animate(Root, OpacityProperty, 0, ShowHideDuration, () =>
        {
            // Only hide if nothing asked for the bar again while it was fading out.
            if (!_viewModel.IsBarVisible)
            {
                Hide();
            }
        });
    }

    private void ReportSize()
    {
        var dpi = VisualTreeHelper.GetDpi(this);
        _viewModel.UpdateWindowSize(ActualWidth, ActualHeight, dpi.DpiScaleX);
        MoveToPosition();
    }

    private void MoveToPosition()
    {
        if (_handle != 0 && _viewModel.WindowPosition is { } position)
        {
            _native.MoveTo(_handle, position);
        }
    }
}
