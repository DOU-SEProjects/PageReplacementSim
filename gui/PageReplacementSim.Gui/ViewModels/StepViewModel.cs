using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.ViewModels;

/// <summary>"Adım Adım" sekmesi: tek algoritmanın oynatılabilir simülasyonu.</summary>
public sealed class StepViewModel : ObservableObject
{
    private static readonly int[] Intervals = [1800, 1300, 900, 550, 300];

    private readonly DispatcherTimer timer = new();
    private IReadOnlyList<int> references = [];
    private int frameCount = 3;
    private AlgorithmKind algorithm = AlgorithmKind.Fifo;
    private Simulation simulation = Simulation.Run(AlgorithmKind.Fifo, [0], 1);
    private int currentStep;
    private bool isPlaying;
    private int speed = 3;

    public StepViewModel()
    {
        timer.Tick += (_, _) => Advance();
        timer.Interval = TimeSpan.FromMilliseconds(Intervals[speed - 1]);

        FirstCommand = new RelayCommand(() => { Stop(); CurrentStep = 0; });
        PreviousCommand = new RelayCommand(() => { Stop(); CurrentStep--; }, () => CurrentStep > 0);
        NextCommand = new RelayCommand(() => { Stop(); CurrentStep++; }, () => CurrentStep < TotalSteps);
        LastCommand = new RelayCommand(() => { Stop(); CurrentStep = TotalSteps; });
        PlayPauseCommand = new RelayCommand(TogglePlay);
    }

    public ICommand FirstCommand { get; }
    public ICommand PreviousCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand LastCommand { get; }
    public ICommand PlayPauseCommand { get; }

    public Simulation Simulation
    {
        get => simulation;
        private set => Set(ref simulation, value);
    }

    public AlgorithmKind Algorithm
    {
        get => algorithm;
        set
        {
            if (!Set(ref algorithm, value)) return;
            Rebuild(resetStep: false);
        }
    }

    public AlgorithmInfo AlgorithmInfo => AlgorithmInfo.Of(algorithm);
    public Brush AlgorithmBrush => Palette.Algo(algorithm);
    public Brush AlgorithmLightBrush => Palette.AlgoLight(algorithm);

    public int TotalSteps => simulation.Steps.Count;

    public int CurrentStep
    {
        get => currentStep;
        set
        {
            if (!Set(ref currentStep, Math.Clamp(value, 0, TotalSteps))) return;
            RaiseStepProperties();
        }
    }

    public StepSnapshot? Current => currentStep == 0 ? null : simulation.Steps[currentStep - 1];

    public bool IsPlaying
    {
        get => isPlaying;
        private set
        {
            if (Set(ref isPlaying, value)) OnPropertyChanged(nameof(PlayGlyph));
        }
    }

    /// <summary>Segoe MDL2 Assets: Play / Pause.</summary>
    public string PlayGlyph => isPlaying ? "" : "";

    /// <summary>1 (yavaş) – 5 (hızlı).</summary>
    public int Speed
    {
        get => speed;
        set
        {
            if (!Set(ref speed, Math.Clamp(value, 1, 5))) return;
            timer.Interval = TimeSpan.FromMilliseconds(Intervals[speed - 1]);
            OnPropertyChanged(nameof(SpeedText));
        }
    }

    public string SpeedText => $"{Intervals[speed - 1] / 1000.0:0.0#} sn/adım";

    public string StepLabel => currentStep == 0 ? "Başlangıç" : $"Adım {currentStep} / {TotalSteps}";

    public string StatusText => Current is null ? "HAZIR" : Current.Info.Hit ? "HIT ✓" : "PAGE FAULT ✗";

    public Brush StatusBrush => Current is null ? Palette.Muted : Current.Info.Hit ? Palette.Hit : Palette.Fault;
    public Brush StatusBackground => Current is null ? Palette.Subtle : Current.Info.Hit ? Palette.HitBg : Palette.FaultBg;

    public string Title => Current?.Title ?? "Bellek boş — simülasyon başlamaya hazır";

    public IReadOnlyList<string> Details => Current?.Details ??
    [
        $"{simulation.FrameCount} çerçevenin hepsi boş. Gelecek ilk {Math.Min(simulation.FrameCount, TotalSteps)} farklı sayfa boş çerçevelere yerleşecek.",
        $"Kural ({AlgorithmInfo.Name}): {AlgorithmInfo.Rule.ToLowerInvariant()}.",
        "▶ Oynat'a basın ya da → tuşuyla adım adım ilerleyin.",
    ];

    public int Hits => Current?.Hits ?? 0;
    public int Faults => Current?.Faults ?? 0;
    public double HitRatio => currentStep == 0 ? 0 : (double)Hits / currentStep;
    public string HitRatioText => $"%{HitRatio * 100:0.#}";
    public string FinalSummary =>
        $"Dizinin tamamında: {simulation.Faults} fault · {simulation.Hits} hit · isabet %{simulation.HitRatio * 100:0.#}";

    public void Update(IReadOnlyList<int> references, int frameCount, bool resetStep)
    {
        this.references = references;
        this.frameCount = frameCount;
        Rebuild(resetStep);
    }

    private void Rebuild(bool resetStep)
    {
        Simulation = Simulation.Run(algorithm, references, frameCount);
        if (resetStep) Stop();
        currentStep = resetStep ? 0 : Math.Min(currentStep, TotalSteps);
        OnPropertiesChanged(nameof(CurrentStep), nameof(TotalSteps), nameof(AlgorithmInfo),
            nameof(AlgorithmBrush), nameof(AlgorithmLightBrush), nameof(FinalSummary));
        RaiseStepProperties();
    }

    private void RaiseStepProperties() =>
        OnPropertiesChanged(nameof(Current), nameof(StepLabel), nameof(StatusText), nameof(StatusBrush),
            nameof(StatusBackground), nameof(Title), nameof(Details), nameof(Hits), nameof(Faults),
            nameof(HitRatio), nameof(HitRatioText));

    private void TogglePlay()
    {
        if (IsPlaying) { Stop(); return; }
        if (currentStep >= TotalSteps) CurrentStep = 0;
        IsPlaying = true;
        Advance();
        timer.Start();
    }

    private void Advance()
    {
        if (currentStep >= TotalSteps) { Stop(); return; }
        CurrentStep++;
        if (currentStep >= TotalSteps) Stop();
    }

    public void Stop()
    {
        timer.Stop();
        IsPlaying = false;
    }
}
