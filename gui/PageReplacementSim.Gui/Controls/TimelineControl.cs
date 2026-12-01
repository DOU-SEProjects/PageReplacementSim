using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.Controls;

/// <summary>
/// Ders kitaplarındaki sayfa değiştirme tablosu: sütunlar adımlar, satırlar çerçeveler.
/// CurrentStep = -1 ise tüm adımlar gösterilir (karşılaştırma görünümü).
/// </summary>
public sealed class TimelineControl : ContentControl
{
    public static readonly DependencyProperty SimulationProperty = DependencyProperty.Register(
        nameof(Simulation), typeof(Simulation), typeof(TimelineControl), new PropertyMetadata(null, OnChanged));

    public static readonly DependencyProperty CurrentStepProperty = DependencyProperty.Register(
        nameof(CurrentStep), typeof(int), typeof(TimelineControl), new PropertyMetadata(-1, OnChanged));

    public static readonly DependencyProperty CompactProperty = DependencyProperty.Register(
        nameof(Compact), typeof(bool), typeof(TimelineControl), new PropertyMetadata(false, OnChanged));

    public Simulation? Simulation
    {
        get => (Simulation?)GetValue(SimulationProperty);
        set => SetValue(SimulationProperty, value);
    }

    public int CurrentStep
    {
        get => (int)GetValue(CurrentStepProperty);
        set => SetValue(CurrentStepProperty, value);
    }

    public bool Compact
    {
        get => (bool)GetValue(CompactProperty);
        set => SetValue(CompactProperty, value);
    }

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((TimelineControl)d).Rebuild();

    // Satır başlıkları sabit kalır, yalnızca adım sütunları yatay kayar.
    private readonly ScrollViewer scroller = new()
    {
        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
    };
    private readonly Border labelHost = new();

    private void Rebuild()
    {
        var sim = Simulation;
        if (sim is null) { scroller.Content = null; labelHost.Child = null; return; }

        bool compact = Compact;
        bool showAll = CurrentStep < 0;
        int current = showAll ? sim.Steps.Count : CurrentStep;
        double colWidth = compact ? 36 : 50;
        double cellHeight = compact ? 30 : 46;
        double numberSize = compact ? 14 : 18;
        bool isClock = sim.Algorithm == AlgorithmKind.Clock;
        var algoBrush = Palette.Algo(sim.Algorithm);

        var grid = new Grid { HorizontalAlignment = HorizontalAlignment.Left, SnapsToDevicePixels = true };
        var labels = new Grid { Width = compact ? 72 : 80 };
        foreach (var _ in sim.Steps) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(colWidth) });

        // Satırlar: [adım no] sayfa, çerçeveler..., sonuç
        int row = 0;
        int stepRow = -1;
        if (!compact) { grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(20) }); stepRow = row++; }
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(compact ? 32 : 40) });
        int pageRow = row++;
        int firstFrameRow = row;
        for (int f = 0; f < sim.FrameCount; f++) { grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(cellHeight + 4) }); row++; }
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(compact ? 30 : 38) });
        int resultRow = row;

        // Geçerli sütunun arka plan vurgusu (en altta çizilir).
        if (!showAll && current > 0)
        {
            var highlight = new Border { Background = Palette.CurrentColumn, CornerRadius = new CornerRadius(10), Margin = new Thickness(1, 0, 1, 0) };
            Grid.SetColumn(highlight, current - 1);
            Grid.SetRowSpan(highlight, grid.RowDefinitions.Count);
            grid.Children.Add(highlight);
        }

        // Satır başlıkları
        void Label(string text, int r)
        {
            var tb = Ui.Text(text, compact ? 11 : 12.5, Palette.Muted, FontWeights.SemiBold);
            Grid.SetRow(tb, r);
            labels.Children.Add(tb);
        }
        if (stepRow >= 0) Label("Adım", stepRow);
        Label("Gelen sayfa", pageRow);
        for (int f = 0; f < sim.FrameCount; f++) Label($"Çerçeve {f + 1}", firstFrameRow + f);
        Label("Sonuç", resultRow);

        FrameworkElement? currentChip = null;

        for (int s = 0; s < sim.Steps.Count; s++)
        {
            var step = sim.Steps[s];
            int col = s;
            bool revealed = s < current;
            bool isCurrent = !showAll && s == current - 1;

            if (stepRow >= 0)
            {
                var num = Ui.Text((s + 1).ToString(), 11, isCurrent ? Palette.Text : Palette.Faint,
                    isCurrent ? FontWeights.Bold : FontWeights.Normal, align: TextAlignment.Center);
                Place(grid, num, stepRow, col);
            }

            // Gelen sayfa
            var pageChip = Ui.Chip(
                Ui.Text(step.Page.ToString(), compact ? 13 : 16, isCurrent ? Brushes.White : Palette.Text, FontWeights.Bold, true, TextAlignment.Center),
                isCurrent ? algoBrush : Palette.Subtle, radius: 7, padding: new Thickness(0),
                margin: new Thickness(3, 4, 3, 4));
            pageChip.Opacity = revealed || showAll ? 1 : 0.45;
            Place(grid, pageChip, pageRow, col);
            if (isCurrent) currentChip = pageChip;

            // Çerçeveler
            for (int f = 0; f < sim.FrameCount; f++)
            {
                var cell = BuildCell(step, f, revealed, compact, numberSize, isClock);
                Place(grid, cell, firstFrameRow + f, col);
            }

            // Sonuç
            if (revealed)
            {
                bool hit = step.Info.Hit;
                var mark = Ui.Chip(
                    Ui.Text(hit ? "✓" : "✗", compact ? 13 : 16, hit ? Palette.Hit : Palette.Fault, FontWeights.Bold, align: TextAlignment.Center),
                    hit ? Palette.HitBg : Palette.FaultBg, radius: 20, padding: new Thickness(0),
                    margin: new Thickness(compact ? 5 : 8, 3, compact ? 5 : 8, 3));
                mark.ToolTip = hit ? "HIT — sayfa bellekteydi" : "PAGE FAULT — sayfa diskten yüklendi";
                Place(grid, mark, resultRow, col);
            }
        }

        foreach (var rd in grid.RowDefinitions) labels.RowDefinitions.Add(new RowDefinition { Height = rd.Height });
        scroller.Content = grid;
        if (Content is null) {
            var root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(scroller, 1);
            root.Children.Add(labelHost);
            root.Children.Add(scroller);
            Content = root;
        }
        labelHost.Child = labels;

        if (currentChip is not null)
        {
            var target = currentChip;
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
                target.BringIntoView(new Rect(-colWidth * 3, 0, colWidth * 7, target.ActualHeight)));
        }
    }

    private static Border BuildCell(StepSnapshot step, int frame, bool revealed, bool compact, double numberSize, bool isClock)
    {
        var cell = new Border
        {
            CornerRadius = new CornerRadius(7),
            Margin = new Thickness(3, 2, 3, 2),
            BorderThickness = new Thickness(1.5),
        };

        if (!revealed)
        {
            cell.Background = Palette.Ghost;
            cell.BorderBrush = Palette.Ghost;
            return cell;
        }

        var state = step.After[frame];
        bool isTarget = step.Info.FrameIndex == frame;
        bool loaded = isTarget && !step.Info.Hit;
        bool hit = isTarget && step.Info.Hit;

        if (state.IsEmpty)
        {
            cell.Background = Palette.Ghost;
            cell.BorderBrush = Palette.Line;
            cell.Child = Ui.Text("–", numberSize - 4, Palette.Faint, align: TextAlignment.Center);
            cell.ToolTip = "Boş çerçeve";
            return cell;
        }

        cell.Background = loaded ? Palette.FaultBg : hit ? Palette.HitBg : Palette.Card;
        cell.BorderBrush = loaded ? Palette.Fault : hit ? Palette.Hit : Palette.Line;
        var fg = loaded ? Palette.Fault : hit ? Palette.Hit : Palette.Text;

        var inner = new Grid();
        inner.Children.Add(Ui.Text(state.PageId.ToString(), numberSize, fg,
            loaded || hit ? FontWeights.Bold : FontWeights.SemiBold, true, TextAlignment.Center));

        if (loaded && step.Info.EvictedPage is int evicted && !compact)
        {
            var gone = Ui.Text(evicted.ToString(), 10.5, Palette.Muted, FontWeights.SemiBold, true);
            gone.TextDecorations = TextDecorations.Strikethrough;
            gone.HorizontalAlignment = HorizontalAlignment.Left;
            gone.VerticalAlignment = VerticalAlignment.Top;
            gone.Margin = new Thickness(4, 1, 0, 0);
            inner.Children.Add(gone);
        }

        if (isClock && !compact)
        {
            var bit = Ui.Text(state.Reference ? "1" : "0", 10.5, state.Reference ? Palette.Clock : Palette.Faint, FontWeights.Bold, true);
            bit.HorizontalAlignment = HorizontalAlignment.Right;
            bit.VerticalAlignment = VerticalAlignment.Top;
            bit.Margin = new Thickness(0, 1, 4, 0);
            inner.Children.Add(bit);
        }

        cell.Child = inner;
        cell.ToolTip = loaded
            ? step.Info.EvictedPage is int ev ? $"Sayfa {state.PageId} yüklendi, sayfa {ev} çıkarıldı" : $"Sayfa {state.PageId} boş çerçeveye yüklendi"
            : hit ? $"HIT: sayfa {state.PageId} zaten buradaydı" : $"Sayfa {state.PageId}";
        return cell;
    }

    private static void Place(Grid grid, UIElement element, int row, int col)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, col);
        grid.Children.Add(element);
    }
}
