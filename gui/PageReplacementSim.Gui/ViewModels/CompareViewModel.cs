using System.Windows;
using System.Windows.Media;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.ViewModels;

public sealed class CompareItem
{
    public required Simulation Simulation { get; init; }
    public required bool IsBest { get; init; }
    public required bool IsWorst { get; init; }

    public AlgorithmInfo Info => Simulation.Info;
    public Brush Brush => Palette.Algo(Simulation.Algorithm);
    public Brush LightBrush => Palette.AlgoLight(Simulation.Algorithm);
    public int Faults => Simulation.Faults;
    public int Hits => Simulation.Hits;
    public string HitRatioText => $"%{Simulation.HitRatio * 100:0.#}";
    public GridLength FaultWidth => new(Math.Max(Faults, 0.0001), GridUnitType.Star);
    public GridLength HitWidth => new(Math.Max(Hits, 0.0001), GridUnitType.Star);
    public string Badge => IsBest ? "🏆 En az fault" : IsWorst ? "En çok fault" : "";
}

/// <summary>"Karşılaştırma" sekmesi: dört algoritma aynı girdiyle.</summary>
public sealed class CompareViewModel : ObservableObject
{
    private IReadOnlyList<CompareItem> items = [];
    private string summary = "";

    public IReadOnlyList<CompareItem> Items
    {
        get => items;
        private set => Set(ref items, value);
    }

    public string Summary
    {
        get => summary;
        private set => Set(ref summary, value);
    }

    public void Update(IReadOnlyList<int> references, int frameCount)
    {
        var sims = Enum.GetValues<AlgorithmKind>().Select(k => Simulation.Run(k, references, frameCount)).ToList();
        int best = sims.Min(s => s.Faults);
        int worst = sims.Max(s => s.Faults);
        Items = sims.Select(s => new CompareItem
        {
            Simulation = s,
            IsBest = s.Faults == best,
            IsWorst = s.Faults == worst && worst != best,
        }).ToList();

        var bestNames = string.Join(", ", sims.Where(s => s.Faults == best).Select(s => s.Info.Name));
        var opt = sims.First(s => s.Algorithm == AlgorithmKind.Optimal);
        var practical = sims.Where(s => s.Algorithm != AlgorithmKind.Optimal).ToList();
        int practicalBest = practical.Min(s => s.Faults);
        var practicalNames = string.Join(", ", practical.Where(s => s.Faults == practicalBest).Select(s => s.Info.Name));
        Summary = $"{references.Count} erişim, {frameCount} çerçeve. En az fault: {bestNames} ({best}). " +
                  $"Gerçek sistemde uygulanabilenlerin en iyisi: {practicalNames} ({practicalBest}); " +
                  (practicalBest == opt.Faults
                      ? "OPT'nin teorik alt sınırına ulaştı."
                      : $"OPT'nin teorik alt sınırından ({opt.Faults}) {practicalBest - opt.Faults} fault fazla.");
    }
}
