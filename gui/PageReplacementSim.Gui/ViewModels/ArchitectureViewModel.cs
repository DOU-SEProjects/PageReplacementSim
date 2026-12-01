using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;
using PageReplacementSim.Core;

namespace PageReplacementSim.Gui.ViewModels;

public sealed record ValidationRow(string Algorithm, Brush AlgorithmBrush, string Icon, Brush IconBrush, string Text);

/// <summary>"Proje" sekmesi: mimari ve C++ simülatörüyle canlı doğrulama.</summary>
public sealed class ArchitectureViewModel : ObservableObject
{
    private readonly MainViewModel main;
    private string status = "";
    private bool isBusy;

    public ArchitectureViewModel(MainViewModel main)
    {
        this.main = main;
        ValidateCommand = new RelayCommand(async () => await ValidateAsync(), () => !isBusy);
    }

    public ICommand ValidateCommand { get; }
    public ObservableCollection<ValidationRow> Results { get; } = [];

    public string? ExePath => main.RepoRoot is null ? null : CppValidator.FindSimulatorExe(main.RepoRoot);

    public string ExeText => ExePath is { } p
        ? $"Bulunan C++ programı: {Path.GetRelativePath(main.RepoRoot!, p)}"
        : "C++ simulator.exe bulunamadı. Depo kökünde 'make' ile derleyin, sonra tekrar deneyin.";

    public string Status
    {
        get => status;
        private set => Set(ref status, value);
    }

    public bool IsBusy
    {
        get => isBusy;
        private set => Set(ref isBusy, value);
    }

    /// <summary>Girdi değişince eski doğrulama sonucunu temizle.</summary>
    public void Invalidate()
    {
        Results.Clear();
        Status = "";
    }

    private async Task ValidateAsync()
    {
        OnPropertiesChanged(nameof(ExePath), nameof(ExeText));
        Results.Clear();
        if (ExePath is not { } exe)
        {
            Status = "Doğrulama yapılamadı: C++ programı yok.";
            return;
        }

        IsBusy = true;
        Status = "C++ simülatörü çalıştırılıyor...";
        var refs = main.References;
        int frames = main.FrameCount;
        try
        {
            var comparisons = await Task.Run(() =>
                Enum.GetValues<AlgorithmKind>().Select(k => CppValidator.Compare(exe, k, refs, frames)).ToList());

            foreach (var c in comparisons)
            {
                var info = AlgorithmInfo.Of(c.Algorithm);
                Results.Add(c.Matches
                    ? new ValidationRow(info.Name, Palette.Algo(c.Algorithm), "✓", Palette.Hit,
                        $"{c.StepsCompared} adımın hepsi birebir aynı · {c.CppFaults} fault / {c.CppHits} hit")
                    : new ValidationRow(info.Name, Palette.Algo(c.Algorithm), "✗", Palette.Fault,
                        c.FirstDifference ?? $"Toplamlar farklı: C++ {c.CppFaults}/{c.CppHits}, C# {c.CsFaults}/{c.CsHits}"));
            }
            int ok = comparisons.Count(c => c.Matches);
            Status = ok == comparisons.Count
                ? $"C++ programı ve görselleştirici aynı sonucu verdi ({refs.Count} erişim, {frames} çerçeve)."
                : $"{comparisons.Count - ok} algoritmada fark bulundu.";
        }
        catch (Exception ex)
        {
            Status = "Hata: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
