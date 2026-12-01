using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PageReplacementSim.Core;
using PageReplacementSim.Gui.ViewModels;

namespace PageReplacementSim.Gui.Controls;

/// <summary>Çerçeve sayısı (x) – fault sayısı (y) çizgi grafiği; Belady anomalileri işaretlenir.</summary>
public sealed class FrameChart : Canvas
{
    public static readonly DependencyProperty DataProperty = DependencyProperty.Register(
        nameof(Data), typeof(AnalysisData), typeof(FrameChart), new PropertyMetadata(null, (d, _) => ((FrameChart)d).Redraw()));

    public FrameChart()
    {
        SizeChanged += (_, _) => Redraw();
        ClipToBounds = true;
    }

    public AnalysisData? Data
    {
        get => (AnalysisData?)GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    private void Redraw()
    {
        Children.Clear();
        var data = Data;
        double w = ActualWidth, h = ActualHeight;
        if (data is null || w < 100 || h < 100) return;

        const double left = 56, right = 24, top = 20, bottom = 46;
        double plotW = w - left - right, plotH = h - top - bottom;
        int maxY = Math.Max(1, data.ReferenceCount);
        int yStep = maxY <= 12 ? 1 : maxY <= 30 ? 2 : 5;
        int yTop = (int)Math.Ceiling(maxY / (double)yStep) * yStep;

        double X(double frames) => left + (frames - 1) / Math.Max(1, data.MaxFrames - 1) * plotW;
        double Y(double faults) => top + plotH - faults / yTop * plotH;

        // Izgara ve eksen etiketleri
        for (int y = 0; y <= yTop; y += yStep)
        {
            Add(new Line { X1 = left, X2 = left + plotW, Y1 = Y(y), Y2 = Y(y), Stroke = y == 0 ? Palette.Faint : Palette.Line, StrokeThickness = 1 });
            var t = Ui.Text(y.ToString(), 11.5, Palette.Muted, mono: true);
            Add(t, left - 30, Y(y) - 8);
        }
        for (int f = 1; f <= data.MaxFrames; f++)
        {
            var t = Ui.Text(f.ToString(), 12.5, f == data.CurrentFrames ? Palette.Text : Palette.Muted,
                f == data.CurrentFrames ? FontWeights.Bold : FontWeights.Normal, true);
            Add(t, X(f) - 4, top + plotH + 8);
        }
        Add(Ui.Text("Çerçeve sayısı →", 12, Palette.Muted, FontWeights.SemiBold), left + plotW - 110, top + plotH + 26);
        var yLabel = Ui.Text("Page fault", 12, Palette.Muted, FontWeights.SemiBold);
        yLabel.LayoutTransform = new RotateTransform(-90);
        Add(yLabel, 4, top + plotH / 2 - 30);

        // Seçili çerçeve sayısı
        Add(new Line
        {
            X1 = X(data.CurrentFrames), X2 = X(data.CurrentFrames), Y1 = top, Y2 = top + plotH,
            Stroke = Palette.Faint, StrokeThickness = 1.5, StrokeDashArray = [4, 4],
        });

        // Seriler; çakışan çizgiler görünsün diye her seri hafifçe kaydırılır.
        var kinds = Enum.GetValues<AlgorithmKind>();
        for (int k = 0; k < kinds.Length; k++)
        {
            var kind = kinds[k];
            var values = data.Faults[kind];
            double dx = (k - 1.5) * 3;
            var brush = Palette.Algo(kind);
            var line = new Polyline { Stroke = brush, StrokeThickness = 3, StrokeLineJoin = PenLineJoin.Round };
            for (int f = 1; f <= values.Length; f++) line.Points.Add(new Point(X(f) + dx, Y(values[f - 1])));
            Add(line);
            for (int f = 1; f <= values.Length; f++)
            {
                var dot = new Ellipse { Width = 9, Height = 9, Fill = Palette.Card, Stroke = brush, StrokeThickness = 2.5, ToolTip = $"{AlgorithmInfo.Of(kind).Name}: {f} çerçeve → {values[f - 1]} fault" };
                Add(dot, X(f) + dx - 4.5, Y(values[f - 1]) - 4.5);
            }
        }

        // Anomaliler
        // Aynı noktadaki anomaliler (ör. FIFO ve Clock) tek etikette birleştirilir.
        foreach (var group in data.Anomalies.GroupBy(a => (a.ToFrames, a.FromFaults, a.ToFaults)))
        {
            var a = group.First();
            double cx = X(a.ToFrames), cy = Y(a.ToFaults);
            Add(new Ellipse { Width = 34, Height = 34, Stroke = Palette.Fault, StrokeThickness = 2.5, Fill = new SolidColorBrush(Color.FromArgb(30, 220, 38, 38)) }, cx - 17, cy - 17);
            string names = string.Join(" + ", group.Select(g => AlgorithmInfo.Of(g.Algorithm).Name));
            var label = Ui.Chip(Ui.Text($"Belady anomalisi!  {names}: {a.FromFrames}→{a.ToFrames} çerçeve, fault {a.FromFaults}→{a.ToFaults}", 12, Brushes.White, FontWeights.Bold),
                Palette.Fault, radius: 6, padding: new Thickness(8, 3, 8, 3));
            Add(label, Math.Min(cx + 20, left + plotW - 360), cy - 40);
        }
    }

    private void Add(UIElement e, double x = 0, double y = 0)
    {
        SetLeft(e, x);
        SetTop(e, y);
        Children.Add(e);
    }
}

/// <summary>Algoritma × çerçeve sayısı fault tablosu.</summary>
public sealed class FrameTable : ContentControl
{
    public static readonly DependencyProperty DataProperty = DependencyProperty.Register(
        nameof(Data), typeof(AnalysisData), typeof(FrameTable), new PropertyMetadata(null, (d, _) => ((FrameTable)d).Rebuild()));

    public AnalysisData? Data
    {
        get => (AnalysisData?)GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    private void Rebuild()
    {
        var data = Data;
        if (data is null) { Content = null; return; }

        var grid = new Grid { HorizontalAlignment = HorizontalAlignment.Left };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
        for (int f = 1; f <= data.MaxFrames; f++) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(52) });
        var kinds = Enum.GetValues<AlgorithmKind>();
        for (int r = 0; r <= kinds.Length; r++) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });

        // Seçili sütun vurgusu
        var hl = new Border { Background = Palette.CurrentColumn, CornerRadius = new CornerRadius(8) };
        Grid.SetColumn(hl, data.CurrentFrames);
        Grid.SetRowSpan(hl, kinds.Length + 1);
        grid.Children.Add(hl);

        Put(grid, Ui.Text("Çerçeve →", 12, Palette.Muted, FontWeights.SemiBold), 0, 0);
        for (int f = 1; f <= data.MaxFrames; f++)
            Put(grid, Ui.Text(f.ToString(), 13, Palette.Muted, FontWeights.Bold, true, TextAlignment.Center), 0, f);

        var anomalyCells = data.Anomalies.Select(a => (a.Algorithm, a.ToFrames)).ToHashSet();
        for (int k = 0; k < kinds.Length; k++)
        {
            var kind = kinds[k];
            var name = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            name.Children.Add(new Border { Width = 12, Height = 12, CornerRadius = new CornerRadius(3), Background = Palette.Algo(kind), Margin = new Thickness(0, 0, 8, 0) });
            name.Children.Add(Ui.Text(AlgorithmInfo.Of(kind).Name, 13.5, Palette.Text, FontWeights.SemiBold));
            Put(grid, name, k + 1, 0);

            var values = data.Faults[kind];
            for (int f = 1; f <= values.Length; f++)
            {
                bool anomaly = anomalyCells.Contains((kind, f));
                UIElement cell = anomaly
                    ? Ui.Chip(Ui.Text($"{values[f - 1]}↑", 14, Palette.Fault, FontWeights.Bold, true, TextAlignment.Center),
                        Palette.FaultBg, Palette.Fault, 6, new Thickness(0, 2, 0, 2), new Thickness(6, 4, 6, 4))
                    : Ui.Text(values[f - 1].ToString(), 14, Palette.Text, f == data.CurrentFrames ? FontWeights.Bold : FontWeights.Normal, true, TextAlignment.Center);
                Put(grid, cell, k + 1, f);
            }
        }
        Content = grid;
    }

    private static void Put(Grid grid, UIElement e, int row, int col)
    {
        Grid.SetRow(e, row);
        Grid.SetColumn(e, col);
        grid.Children.Add(e);
    }
}
