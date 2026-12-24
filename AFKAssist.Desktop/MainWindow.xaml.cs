using System.ComponentModel;
using System.Windows;
using System.Windows.Interop;
using AFKAssist.Data.Enums;
using AFKAssist.Data.Helpers;
using AFKAssist.Desktop.Interop;
using AFKAssist.Services.Simulation;
using Microsoft.Web.WebView2.Core;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace AFKAssist.Desktop;

public sealed partial class MainWindow : Window
{
    private const string StopItem = "Stop";
    private const string OpenItem = "Open";
    private const string ExitItem = "Exit";

    private readonly MainViewModel _mainViewModel;
    private readonly Forms.NotifyIcon _trayIcon;

    public bool IsUpdating { get; set; }

    public MainWindow(IServiceProvider services, MainViewModel mainViewModel)
    {
        InitializeComponent();
        _mainViewModel = mainViewModel;
        WebView.Services = services;
        WebView.BlazorWebViewInitialized += (_, eventArgs) =>
            SetUpBrowser(eventArgs.WebView.CoreWebView2);
        SourceInitialized += (_, _) => WindowCaptionTheme.Apply(this);
        StateChanged += (_, _) => HideWhenMinimized();

        Activated += (_, _) => _mainViewModel.RefreshKeyNames();
        Closing += ConfirmClose;

        _trayIcon = new Forms.NotifyIcon
        {
            Icon = Drawing.Icon.FromHandle(
                WindowIcon.Extract(
                    Environment.ProcessPath!,
                    Forms.SystemInformation.SmallIconSize.Width
                )
            ),
            Text = AppInfo.DisplayName,
            Visible = true,
        };
        _trayIcon.MouseUp += (_, eventArgs) =>
        {
            if (eventArgs.Button == Forms.MouseButtons.Left)
            {
                ShowFromTray();
            }
            else if (eventArgs.Button == Forms.MouseButtons.Right)
            {
                ShowTrayMenu();
            }
        };

        Closed += (_, _) => _trayIcon.Dispose();

        Width = Math.Min(Width, SystemParameters.WorkArea.Width);
        Height = Math.Min(Height, SystemParameters.WorkArea.Height);
        RestorePlace();
    }

    public void ShowFromTray()
    {
        Show();
        if (WindowState == WindowState.Minimized)
        {
            WindowState = WindowState.Normal;
        }

        Activate();
    }

    private void ShowTrayMenu()
    {
        var startItem = _mainViewModel.StartButtonLabel;
        string?[] items = _mainViewModel.IsRunning
            ? [startItem, StopItem, null, OpenItem, ExitItem]
            : [startItem, null, OpenItem, ExitItem];
        var picked = TrayMenu.Show(new WindowInteropHelper(this).EnsureHandle(), items);

        if (picked == _mainViewModel.StartButtonLabel)
        {
            _mainViewModel.StartOrPause();

            if (_mainViewModel.Notice is { Kind: LogKind.Error })
            {
                ShowFromTray();
            }
        }
        else if (picked == StopItem)
        {
            _mainViewModel.Stop();
        }
        else if (picked == OpenItem)
        {
            ShowFromTray();
        }
        else if (picked == ExitItem)
        {
            Close();
        }
    }

    private void HideWhenMinimized()
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
        }
    }

    private void RestorePlace()
    {
        if (_mainViewModel.WindowLeft is not { } left || _mainViewModel.WindowTop is not { } top)
        {
            return;
        }

        Rect screens = new(
            SystemParameters.VirtualScreenLeft,
            SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenWidth,
            SystemParameters.VirtualScreenHeight
        );

        if (screens.Contains(new Point(left + (Width / 2), top + SystemParameters.CaptionHeight)))
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            (Left, Top) = (left, top);
        }
    }

    private void ConfirmClose(object? sender, CancelEventArgs eventArgs)
    {
        if (IsUpdating)
        {
            eventArgs.Cancel = true;
            _ = Dispatcher.BeginInvoke(() =>
                MessageBox.Show(
                    this,
                    "The update is downloading and restarts the app when done",
                    "Updating",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                )
            );
            return;
        }

        _mainViewModel.Stop();
        if (WindowState == WindowState.Normal)
        {
            (_mainViewModel.WindowLeft, _mainViewModel.WindowTop) = (Left, Top);
        }

        _mainViewModel.SaveSettings();
    }

    private void SetUpBrowser(CoreWebView2 browser)
    {
        WebView.WebView.DefaultBackgroundColor = Drawing.Color.FromArgb(0x20, 0x20, 0x20);

        browser.Settings.AreBrowserAcceleratorKeysEnabled = false;

        browser.Settings.IsZoomControlEnabled = false;
        browser.Settings.IsPinchZoomEnabled = false;
    }
}
