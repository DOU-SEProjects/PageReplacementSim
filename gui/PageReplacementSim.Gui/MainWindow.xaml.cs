using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using PageReplacementSim.Core;
using PageReplacementSim.Gui.ViewModels;

namespace PageReplacementSim.Gui;

public partial class MainWindow : Window
{
    private readonly MainViewModel vm = new();
    private WindowState stateBeforeFullScreen = WindowState.Maximized;
    private bool isFullScreen;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = vm;
        PreviewKeyDown += OnPreviewKeyDown;
        Loaded += (_, _) => Keyboard.Focus(Root);

        // Metin kutusu dışına tıklanınca odak pencereye döner, böylece kısayollar yeniden çalışır.
        PreviewMouseDown += (_, e) =>
        {
            for (var d = e.OriginalSource as DependencyObject; d is not null; d = GetParent(d))
                if (d is TextBox) return;
            if (Keyboard.FocusedElement is TextBox) Keyboard.Focus(Root);
        };

        string[] args = Environment.GetCommandLineArgs();
        int shotIndex = Array.IndexOf(args, "--screenshots");
        if (shotIndex >= 0 && shotIndex + 1 < args.Length)
        {
            string dir = args[shotIndex + 1];
            Loaded += async (_, _) => await SaveScreenshotsAsync(dir);
        }
        else
        {
            WindowState = WindowState.Maximized;
        }
    }

    // ---------------- Klavye kısayolları ----------------
    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        bool ctrl = (Keyboard.Modifiers & ModifierKeys.Control) != 0;
        if (e.Key == Key.F11) { ToggleFullScreen(); e.Handled = true; return; }
        if (e.Key == Key.Escape && isFullScreen) { ToggleFullScreen(); e.Handled = true; return; }
        if (ctrl && e.Key is Key.OemPlus or Key.Add) { vm.Zoom += 0.1; e.Handled = true; return; }
        if (ctrl && e.Key is Key.OemMinus or Key.Subtract) { vm.Zoom -= 0.1; e.Handled = true; return; }
        if (ctrl && e.Key is Key.D0 or Key.NumPad0) { vm.Zoom = 1.0; e.Handled = true; return; }

        // Metin kutusuna yazarken diğer kısayolları devre dışı bırak (Esc ile çıkılır).
        if (Keyboard.FocusedElement is TextBox)
        {
            if (e.Key == Key.Escape) { Keyboard.Focus(Root); e.Handled = true; }
            return;
        }

        var step = vm.Step;
        switch (e.Key)
        {
            case Key.Space: Run(step.PlayPauseCommand); break;
            case Key.Right: Run(step.NextCommand); break;
            case Key.Left: Run(step.PreviousCommand); break;
            case Key.Home: Run(step.FirstCommand); break;
            case Key.End: Run(step.LastCommand); break;
            case Key.D1 or Key.NumPad1: step.Algorithm = AlgorithmKind.Fifo; break;
            case Key.D2 or Key.NumPad2: step.Algorithm = AlgorithmKind.Lru; break;
            case Key.D3 or Key.NumPad3: step.Algorithm = AlgorithmKind.Optimal; break;
            case Key.D4 or Key.NumPad4: step.Algorithm = AlgorithmKind.Clock; break;
            default: return;
        }
        e.Handled = true;

        static void Run(ICommand command)
        {
            if (command.CanExecute(null)) command.Execute(null);
        }
    }

    private static DependencyObject? GetParent(DependencyObject d) =>
        d is Visual or System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d);

    private void OnToggleFullScreen(object sender, RoutedEventArgs e) => ToggleFullScreen();

    private void ToggleFullScreen()
    {
        if (!isFullScreen)
        {
            stateBeforeFullScreen = WindowState;
            WindowStyle = WindowStyle.None;
            WindowState = WindowState.Normal; // Maximized → None geçişinde görev çubuğunu da kaplaması için
            WindowState = WindowState.Maximized;
            if (vm.Zoom < 1.15) vm.Zoom = 1.15;
            isFullScreen = true;
        }
        else
        {
            WindowStyle = WindowStyle.SingleBorderWindow;
            WindowState = stateBeforeFullScreen;
            vm.Zoom = 1.0;
            isFullScreen = false;
        }
    }

    // ---------------- Ekran görüntüsü modu (--screenshots <klasör>) ----------------
    // Sunum slaytları için her ekranın PNG görüntüsünü üretip kapanır.
    private async Task SaveScreenshotsAsync(string dir)
    {
        Directory.CreateDirectory(dir);
        WindowState = WindowState.Normal;
        Width = 1600;
        Height = 960;

        async Task Shot(string name)
        {
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            await Task.Delay(250);
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            var root = (FrameworkElement)Content;
            var dpi = VisualTreeHelper.GetDpi(root);
            var bitmap = new RenderTargetBitmap(
                (int)(root.ActualWidth * dpi.DpiScaleX), (int)(root.ActualHeight * dpi.DpiScaleY),
                dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
            bitmap.Render(root);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            await using var file = File.Create(Path.Combine(dir, name + ".png"));
            encoder.Save(file);
        }

        vm.LoadPreset("belady");
        vm.FrameCount = 3;
        vm.SelectedTab = 0;
        await Shot("01-baslangic");

        (AlgorithmKind Kind, int Step, string Name)[] steps =
        [
            (AlgorithmKind.Fifo, 7, "02-fifo-adim7"),
            (AlgorithmKind.Lru, 7, "03-lru-adim7"),
            (AlgorithmKind.Optimal, 7, "04-opt-adim7"),
        ];
        foreach (var (kind, number, name) in steps)
        {
            vm.Step.Algorithm = kind;
            vm.Step.CurrentStep = number;
            await Shot(name);
        }

        vm.LoadPreset("textbook");
        vm.Step.Algorithm = AlgorithmKind.Clock;
        vm.Step.CurrentStep = 4; // üç sayfanın da biti 1: ibre tam tur atıp hepsine ikinci şans verir
        await Shot("05-clock-adim4");
        vm.FrameCount = 6;
        vm.Step.CurrentStep = 14;
        await Shot("09-clock-6cerceve");
        vm.FrameCount = 3;

        vm.LoadPreset("belady");
        vm.SelectedTab = 1;
        await Shot("06-karsilastirma");
        vm.SelectedTab = 2;
        await Shot("07-belady-analizi");
        vm.SelectedTab = 3;
        if (vm.Architecture.ValidateCommand.CanExecute(null)) vm.Architecture.ValidateCommand.Execute(null);
        for (int i = 0; i < 50 && (vm.Architecture.IsBusy || vm.Architecture.Results.Count == 0); i++) await Task.Delay(100);
        await Shot("08-proje-dogrulama");

        Close();
    }
}
