using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.ViewModels;

/// <summary>Çerçeve analizi grafiği ve tablosu için hesaplanmış veri.</summary>
public sealed record AnalysisData(
    int MaxFrames,
    int CurrentFrames,
    int ReferenceCount,
    int DistinctPages,
    IReadOnlyDictionary<AlgorithmKind, int[]> Faults,
    IReadOnlyList<BeladyAnomaly> Anomalies);

/// <summary>"Çerçeve Analizi" sekmesi: 1..N çerçeve için fault sayıları ve Belady anomalisi.</summary>
public sealed class AnalysisViewModel : ObservableObject
{
    private AnalysisData? data;
    private IReadOnlyList<string> anomalyLines = [];
    private bool hasAnomaly;

    public AnalysisData? Data
    {
        get => data;
        private set => Set(ref data, value);
    }

    public IReadOnlyList<string> AnomalyLines
    {
        get => anomalyLines;
        private set => Set(ref anomalyLines, value);
    }

    public bool HasAnomaly
    {
        get => hasAnomaly;
        private set
        {
            if (Set(ref hasAnomaly, value)) OnPropertyChanged(nameof(NoAnomaly));
        }
    }

    public bool NoAnomaly => !hasAnomaly;

    public void Update(IReadOnlyList<int> references, int frameCount)
    {
        int distinct = references.Distinct().Count();
        int max = Math.Clamp(Math.Max(distinct + 1, frameCount), 7, 12);
        var faults = Enum.GetValues<AlgorithmKind>()
            .ToDictionary(k => k, k => FrameAnalysis.FaultsByFrameCount(k, references, max));
        var anomalies = faults.SelectMany(kv => FrameAnalysis.FindAnomalies(kv.Key, kv.Value)).ToList();

        Data = new AnalysisData(max, frameCount, references.Count, distinct, faults, anomalies);
        HasAnomaly = anomalies.Count > 0;
        AnomalyLines = anomalies
            .Select(a => $"{AlgorithmInfo.Of(a.Algorithm).Name}: {a.FromFrames} → {a.ToFrames} çerçeve yapınca fault {a.FromFaults} → {a.ToFaults} oldu (azalması gerekirken arttı!)")
            .ToList();
    }
}
