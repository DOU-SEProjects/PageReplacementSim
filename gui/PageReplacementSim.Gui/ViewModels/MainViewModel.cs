using System.IO;
using System.Windows.Input;
using Microsoft.Win32;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.ViewModels;

/// <summary>Tüm sekmelerin paylaştığı girdi (referans dizisi + çerçeve sayısı).</summary>
public sealed class MainViewModel : ObservableObject
{
    public const int MinFrames = 1;
    public const int MaxFrames = 10;

    public static readonly int[] BeladySequence = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5];
    public static readonly int[] TextbookSequence = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1];

    private string referenceText = string.Join(' ', BeladySequence);
    private IReadOnlyList<int> references = BeladySequence;
    private string? inputError;
    private int frameCount = 3;
    private double zoom = 1.0;
    private int selectedTab;
    private readonly Random random = new();

    public MainViewModel()
    {
        RepoRoot = CppValidator.FindRepoRoot(AppContext.BaseDirectory);
        Step = new StepViewModel();
        Compare = new CompareViewModel();
        Analysis = new AnalysisViewModel();
        Architecture = new ArchitectureViewModel(this);

        LoadPresetCommand = new RelayCommand(p => LoadPreset(p as string));
        LoadFileCommand = new RelayCommand(LoadFile);
        IncreaseFramesCommand = new RelayCommand(() => FrameCount++, () => FrameCount < MaxFrames);
        DecreaseFramesCommand = new RelayCommand(() => FrameCount--, () => FrameCount > MinFrames);
        ZoomInCommand = new RelayCommand(() => Zoom += 0.1, () => Zoom < 1.6);
        ZoomOutCommand = new RelayCommand(() => Zoom -= 0.1, () => Zoom > 0.8);

        Recompute(resetStep: true);
    }

    public string? RepoRoot { get; }
    public StepViewModel Step { get; }
    public CompareViewModel Compare { get; }
    public AnalysisViewModel Analysis { get; }
    public ArchitectureViewModel Architecture { get; }

    public ICommand LoadPresetCommand { get; }
    public ICommand LoadFileCommand { get; }
    public ICommand IncreaseFramesCommand { get; }
    public ICommand DecreaseFramesCommand { get; }
    public ICommand ZoomInCommand { get; }
    public ICommand ZoomOutCommand { get; }

    public IReadOnlyList<int> References => references;

    public string ReferenceText
    {
        get => referenceText;
        set
        {
            if (!Set(ref referenceText, value)) return;
            try
            {
                var parsed = InputParser.ParseString(value);
                InputError = null;
                if (!parsed.SequenceEqual(references))
                {
                    references = parsed;
                    Recompute(resetStep: true);
                }
            }
            catch (InputException ex)
            {
                InputError = ex.Message + " Simülasyon son geçerli diziyi gösteriyor.";
            }
        }
    }

    public string? InputError
    {
        get => inputError;
        private set => Set(ref inputError, value);
    }

    public string InputSummary =>
        $"{references.Count} erişim · {references.Distinct().Count()} farklı sayfa";

    public int FrameCount
    {
        get => frameCount;
        set
        {
            value = Math.Clamp(value, MinFrames, MaxFrames);
            if (Set(ref frameCount, value)) Recompute(resetStep: false);
        }
    }

    public double Zoom
    {
        get => zoom;
        set
        {
            if (Set(ref zoom, Math.Round(Math.Clamp(value, 0.8, 1.6), 2))) OnPropertyChanged(nameof(ZoomText));
        }
    }

    public string ZoomText => $"%{Zoom * 100:0}";

    public int SelectedTab
    {
        get => selectedTab;
        set => Set(ref selectedTab, value);
    }

    private void Recompute(bool resetStep)
    {
        Step.Update(references, frameCount, resetStep);
        Compare.Update(references, frameCount);
        Analysis.Update(references, frameCount);
        Architecture.Invalidate();
        OnPropertyChanged(nameof(InputSummary));
    }

    private void SetSequence(IEnumerable<int> pages) => ReferenceText = string.Join(' ', pages);

    public void LoadPreset(string? name)
    {
        switch (name)
        {
            case "belady":
                SetSequence(BeladySequence);
                break;
            case "textbook":
                SetSequence(TextbookSequence);
                break;
            case "random":
                // Küçük bir sayfa kümesinden, biraz yerellik içeren rastgele dizi.
                int length = random.Next(14, 21);
                var pages = new List<int>();
                for (int i = 0; i < length; i++)
                {
                    pages.Add(pages.Count > 0 && random.NextDouble() < 0.3
                        ? pages[random.Next(Math.Max(0, pages.Count - 4), pages.Count)]
                        : random.Next(0, 7));
                }
                SetSequence(pages);
                break;
        }
    }

    private void LoadFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Referans dizisi dosyası seç",
            Filter = "Metin dosyaları (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
        };
        if (RepoRoot is not null && Directory.Exists(Path.Combine(RepoRoot, "data")))
            dialog.InitialDirectory = Path.Combine(RepoRoot, "data");
        if (dialog.ShowDialog() != true) return;

        try
        {
            SetSequence(InputParser.ParseFile(dialog.FileName));
        }
        catch (InputException ex)
        {
            InputError = ex.Message;
        }
    }
}
