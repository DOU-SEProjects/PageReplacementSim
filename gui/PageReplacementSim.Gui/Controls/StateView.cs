using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.Controls;

/// <summary>Algoritmanın karar verirken kullandığı iç durumu gösterir (kuyruk, zamanlar, gelecek, saat kadranı).</summary>
public sealed class StateView : ContentControl
{
    public static readonly DependencyProperty SimulationProperty = DependencyProperty.Register(
        nameof(Simulation), typeof(Simulation), typeof(StateView), new PropertyMetadata(null, OnChanged));

    public static readonly DependencyProperty CurrentStepProperty = DependencyProperty.Register(
        nameof(CurrentStep), typeof(int), typeof(StateView), new PropertyMetadata(0, OnChanged));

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

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((StateView)d).Rebuild();

    private void Rebuild()
    {
        var sim = Simulation;
        if (sim is null) { Content = null; return; }
        var step = CurrentStep > 0 && CurrentStep <= sim.Steps.Count ? sim.Steps[CurrentStep - 1] : null;

        Content = sim.Algorithm switch
        {
            AlgorithmKind.Fifo => BuildFifo(sim, step),
            AlgorithmKind.Lru => BuildLru(sim, step),
            AlgorithmKind.Optimal => BuildOpt(sim, step),
            _ => BuildClock(sim, step),
        };
    }

    private static StackPanel Panel(string caption)
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock
        {
            Text = caption,
            FontSize = 13,
            Foreground = Palette.Muted,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 10),
        });
        return panel;
    }

    private static UIElement Empty(StackPanel panel)
    {
        panel.Children.Add(Ui.Text("Bellek henüz boş.", 14, Palette.Faint));
        return panel;
    }

    private static Border PageChip(int page, string sub, Brush accent, Brush light, bool victim)
    {
        var stack = new StackPanel();
        stack.Children.Add(Ui.Text(page.ToString(), 20, Palette.Text, FontWeights.Bold, true, TextAlignment.Center));
        stack.Children.Add(Ui.Text(sub, 11, Palette.Muted, align: TextAlignment.Center));
        var chip = Ui.Chip(stack, victim ? Palette.FaultBg : light, victim ? Palette.Fault : accent, 10,
            new Thickness(12, 6, 12, 6), new Thickness(0, 0, 0, 4));
        chip.MinWidth = 54;
        return chip;
    }

    private static UIElement VictimNote(bool full) =>
        Ui.Text(full ? "Kırmızı kutu: bir sonraki fault'ta çıkarılacak sayfa." : "Bellekte boş çerçeve var; fault olursa önce boş çerçeve kullanılır.",
            12, full ? Palette.Fault : Palette.Muted);

    // ---------- FIFO ----------
    private static UIElement BuildFifo(Simulation sim, StepSnapshot? step)
    {
        var panel = Panel("Sayfalar belleğe giriş sırasıyla bir kuyrukta durur. İsabet sırayı değiştirmez.");
        if (step?.FifoQueue is not { Length: > 0 } queue) return Empty(panel);

        bool full = queue.Length == sim.FrameCount;
        var row = new WrapPanel();
        row.Children.Add(Ui.Text("en eski", 12, Palette.Muted, FontWeights.SemiBold));
        row.Children.Add(Ui.Arrow());
        for (int i = 0; i < queue.Length; i++)
        {
            if (i > 0) row.Children.Add(Ui.Arrow("›"));
            row.Children.Add(PageChip(step.After[queue[i]].PageId, $"Ç{queue[i] + 1}", Palette.Fifo, Palette.FifoLight, full && i == 0));
        }
        row.Children.Add(Ui.Arrow());
        row.Children.Add(Ui.Text("en yeni", 12, Palette.Muted, FontWeights.SemiBold));
        panel.Children.Add(row);
        panel.Children.Add(new Border { Height = 8 });
        panel.Children.Add(VictimNote(full));
        return panel;
    }

    // ---------- LRU ----------
    private static UIElement BuildLru(Simulation sim, StepSnapshot? step)
    {
        var panel = Panel("Her erişim sayfanın zamanını (t) günceller. En küçük t = en uzun süredir kullanılmayan.");
        if (step?.LruOrder is not { Length: > 0 } order) return Empty(panel);

        bool full = order.Length == sim.FrameCount;
        var row = new WrapPanel();
        row.Children.Add(Ui.Text("en eski\nkullanım", 12, Palette.Muted, FontWeights.SemiBold));
        row.Children.Add(Ui.Arrow());
        for (int i = 0; i < order.Length; i++)
        {
            if (i > 0) row.Children.Add(Ui.Arrow("›"));
            var f = step.After[order[i]];
            row.Children.Add(PageChip(f.PageId, $"t={f.LastUsed} · Ç{order[i] + 1}", Palette.Lru, Palette.LruLight, full && i == 0));
        }
        row.Children.Add(Ui.Arrow());
        row.Children.Add(Ui.Text("en yeni\nkullanım", 12, Palette.Muted, FontWeights.SemiBold));
        panel.Children.Add(row);
        panel.Children.Add(Ui.Text($"Şu anki zaman: t={step.Number}", 12, Palette.Muted));
        panel.Children.Add(new Border { Height = 6 });
        panel.Children.Add(VictimNote(full));
        return panel;
    }

    // ---------- OPT ----------
    private static UIElement BuildOpt(Simulation sim, StepSnapshot? step)
    {
        var panel = Panel("Optimal geleceği görür: bellekteki her sayfanın bir sonraki kullanımına bakar.");
        int nextIndex = step?.Number ?? 0;

        // Geleceğin şeridi
        var future = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
        future.Children.Add(Ui.Text("Gelecek: ", 12.5, Palette.Muted, FontWeights.SemiBold));
        if (nextIndex >= sim.References.Count)
            future.Children.Add(Ui.Text("dizi bitti", 12.5, Palette.Faint));
        for (int i = nextIndex; i < sim.References.Count && i < nextIndex + 14; i++)
        {
            future.Children.Add(Ui.Chip(Ui.Text(sim.References[i].ToString(), 13, Palette.Text, FontWeights.SemiBold, true),
                Palette.OptLight, padding: new Thickness(7, 2, 7, 2), margin: new Thickness(0, 2, 4, 2), radius: 5));
        }
        if (sim.References.Count - nextIndex > 14) future.Children.Add(Ui.Text("…", 13, Palette.Muted));
        panel.Children.Add(future);

        if (step?.OptNextUse is null || step.After.All(f => f.IsEmpty)) return Empty(panel);

        bool full = step.After.All(f => !f.IsEmpty);
        int? victim = null;
        if (full)
        {
            // C++ choose_victim ile aynı seçim: hiç kullanılmayacak ilk sayfa, yoksa en uzak olan.
            int far = -1;
            for (int f = 0; f < step.After.Length; f++)
            {
                if (step.OptNextUse[f] is null) { victim = f; break; }
                if (step.OptNextUse[f]!.Value > far) { far = step.OptNextUse[f]!.Value; victim = f; }
            }
        }

        int remaining = Math.Max(1, sim.References.Count - nextIndex);
        var table = new Grid();
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(38) });
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(46) });
        table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (int f = 0; f < step.After.Length; f++)
        {
            table.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
            var state = step.After[f];
            bool isVictim = victim == f;

            var label = Ui.Text($"Ç{f + 1}", 12, Palette.Muted, FontWeights.SemiBold);
            Grid.SetRow(label, f);
            table.Children.Add(label);
            if (state.IsEmpty)
            {
                var e = Ui.Text("boş", 12, Palette.Faint);
                Grid.SetRow(e, f); Grid.SetColumn(e, 1);
                table.Children.Add(e);
                continue;
            }

            var page = Ui.Chip(Ui.Text(state.PageId.ToString(), 16, Palette.Text, FontWeights.Bold, true, TextAlignment.Center),
                isVictim ? Palette.FaultBg : Palette.OptLight, isVictim ? Palette.Fault : Palette.Opt, 8,
                new Thickness(0, 2, 0, 2), new Thickness(0, 4, 8, 4));
            Grid.SetRow(page, f); Grid.SetColumn(page, 1);
            table.Children.Add(page);

            // Metin üstte, altında uzaklığı gösteren ince çubuk (uzun çubuk = daha geç lazım).
            int? next = step.OptNextUse[f];
            double ratio = next is int n ? (double)(n - step.Index) / remaining : 1.0;
            var bar = new Grid { VerticalAlignment = VerticalAlignment.Center };
            bar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            bar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(6) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(ratio, 0.04), GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(1 - ratio, 0.0001), GridUnitType.Star) });
            var text = Ui.Text(next is int m ? $"adım {m + 1}'de lazım ({m - step.Index} adım sonra)" : "∞  bir daha kullanılmayacak",
                12.5, isVictim ? Palette.Fault : Palette.Text, isVictim ? FontWeights.Bold : FontWeights.Normal);
            text.Margin = new Thickness(0, 0, 0, 3);
            Grid.SetColumnSpan(text, 2);
            bar.Children.Add(text);
            var fill = new Border { Background = isVictim ? Palette.Fault : Palette.Opt, CornerRadius = new CornerRadius(3) };
            Grid.SetRow(fill, 1);
            bar.Children.Add(fill);
            var track = new Border { Background = Palette.Subtle, CornerRadius = new CornerRadius(3) };
            Grid.SetRow(track, 1);
            Grid.SetColumn(track, 1);
            bar.Children.Add(track);
            Grid.SetRow(bar, f); Grid.SetColumn(bar, 2);
            table.Children.Add(bar);
        }
        panel.Children.Add(table);
        panel.Children.Add(new Border { Height = 6 });
        panel.Children.Add(VictimNote(full));
        return panel;
    }

    // ---------- CLOCK ----------
    private static UIElement BuildClock(Simulation sim, StepSnapshot? step)
    {
        var panel = Panel("Çerçeveler bir saat kadranında. Turuncu sayı referans biti: 1 = yakın zamanda kullanıldı (ikinci şans hakkı var).");
        int n = sim.FrameCount;
        var frames = step?.After ?? Enumerable.Repeat(new FrameState(-1, false, 0), n).ToArray();
        int hand = step?.ClockHand ?? 0;

        double node = n <= 6 ? 52 : 42;
        double radius = n <= 4 ? 92 : n <= 6 ? 108 : 122;
        double size = 2 * (radius + node / 2 + 22);
        double center = size / 2;
        var canvas = new Canvas { Width = size, Height = size, HorizontalAlignment = HorizontalAlignment.Center };

        canvas.Children.Add(Positioned(new Ellipse { Width = radius * 2, Height = radius * 2, Stroke = Palette.Line, StrokeThickness = 2, StrokeDashArray = [4, 3] },
            center - radius, center - radius));

        Point At(int i, double r)
        {
            double angle = -Math.PI / 2 + 2 * Math.PI * i / n;
            return new Point(center + r * Math.Cos(angle), center + r * Math.Sin(angle));
        }

        // İbre
        var tip = At(hand, radius - node / 2 - 4);
        canvas.Children.Add(new Line { X1 = center, Y1 = center, X2 = tip.X, Y2 = tip.Y, Stroke = Palette.Clock, StrokeThickness = 4, StrokeEndLineCap = PenLineCap.Triangle });
        canvas.Children.Add(Positioned(new Ellipse { Width = 14, Height = 14, Fill = Palette.Clock }, center - 7, center - 7));
        var handLabel = Ui.Text("ibre", 11, Palette.Clock, FontWeights.Bold);
        var opposite = At(hand, -22); // ibrenin tam tersi yönünde, çizgiyle çakışmasın
        canvas.Children.Add(Positioned(handLabel, opposite.X - 11, opposite.Y - 8));

        for (int i = 0; i < n; i++)
        {
            var f = frames[i];
            bool isTarget = step is not null && step.Info.FrameIndex == i;
            bool loaded = isTarget && !step!.Info.Hit;
            bool hit = isTarget && step!.Info.Hit;
            bool cleared = step is not null && step.Info.ClearedFrames.Contains(i);

            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            stack.Children.Add(Ui.Text(f.IsEmpty ? "–" : f.PageId.ToString(), node > 45 ? 18 : 15,
                loaded ? Palette.Fault : hit ? Palette.Hit : f.IsEmpty ? Palette.Faint : Palette.Text, FontWeights.Bold, true, TextAlignment.Center));
            if (!f.IsEmpty)
                stack.Children.Add(Ui.Text($"bit {(f.Reference ? 1 : 0)}", 10.5, f.Reference ? Palette.Clock : Palette.Muted, FontWeights.SemiBold, align: TextAlignment.Center));

            var circle = new Border
            {
                Width = node,
                Height = node,
                CornerRadius = new CornerRadius(node / 2),
                Background = loaded ? Palette.FaultBg : hit ? Palette.HitBg : cleared ? Palette.WarnBg : f.IsEmpty ? Palette.Ghost : Palette.Card,
                BorderBrush = loaded ? Palette.Fault : hit ? Palette.Hit : cleared ? Palette.Warn : i == hand ? Palette.Clock : Palette.Line,
                BorderThickness = new Thickness(i == hand || isTarget || cleared ? 2.5 : 1.5),
                Child = stack,
                ToolTip = $"Çerçeve {i + 1}",
            };
            var p = At(i, radius);
            canvas.Children.Add(Positioned(circle, p.X - node / 2, p.Y - node / 2));

            var label = Ui.Text($"Ç{i + 1}", 10.5, Palette.Muted, FontWeights.SemiBold);
            var lp = At(i, radius + node / 2 + 11);
            canvas.Children.Add(Positioned(label, lp.X - 9, lp.Y - 8));
        }

        panel.Children.Add(canvas);

        var legend = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        void Key(Brush bg, Brush border, string text)
        {
            legend.Children.Add(new Border { Width = 14, Height = 14, CornerRadius = new CornerRadius(7), Background = bg, BorderBrush = border, BorderThickness = new Thickness(2), Margin = new Thickness(0, 0, 5, 0) });
            var t = Ui.Text(text, 11.5, Palette.Muted);
            t.Margin = new Thickness(0, 0, 12, 0);
            legend.Children.Add(t);
        }
        Key(Palette.WarnBg, Palette.Warn, "ikinci şans (1→0)");
        Key(Palette.FaultBg, Palette.Fault, "yeni yüklenen");
        Key(Palette.HitBg, Palette.Hit, "hit");
        panel.Children.Add(legend);
        return panel;
    }

    private static UIElement Positioned(UIElement element, double left, double top)
    {
        Canvas.SetLeft(element, left);
        Canvas.SetTop(element, top);
        return element;
    }
}
