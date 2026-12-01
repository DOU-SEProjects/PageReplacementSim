using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace PageReplacementSim.Core;

/// <summary>Tek algoritma için C# ve C++ çıktılarının karşılaştırması.</summary>
public sealed record CppComparison(
    AlgorithmKind Algorithm,
    bool Matches,
    int CppFaults,
    int CppHits,
    int CsFaults,
    int CsHits,
    int StepsCompared,
    string? FirstDifference);

/// <summary>
/// Ekibin C++ simülatörünü (make ile üretilen simulator.exe) aynı girdiyle çalıştırır ve
/// adım adım çıktısını C# görselleştiricinin sonuçlarıyla karşılaştırır.
/// </summary>
public static partial class CppValidator
{
    // "[Adım 1] Gelen: 7 | Çerçeveler: [7, -, -] | Durum: FAULT" — Türkçe harflerin kodlamasından bağımsız eşleşir.
    [GeneratedRegex(@"^\[\S+ (\d+)\] \S+: (\d+) \| \S+: \[([^\]]*)\] \| \S+: (HIT|FAULT)", RegexOptions.Multiline)]
    private static partial Regex StepLine();

    /// <summary>Depo kökünü (Makefile ve src/ bulunan klasör) başlangıç klasöründen yukarı doğru arar.</summary>
    public static string? FindRepoRoot(string startDirectory)
    {
        for (var dir = new DirectoryInfo(startDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Makefile")) && Directory.Exists(Path.Combine(dir.FullName, "src")))
                return dir.FullName;
        }
        return null;
    }

    public static string? FindSimulatorExe(string repoRoot)
    {
        string[] candidates =
        [
            Path.Combine(repoRoot, "simulator.exe"),
            Path.Combine(repoRoot, "build", "simulator.exe"),
            Path.Combine(repoRoot, "simulator"),
        ];
        return candidates.FirstOrDefault(File.Exists);
    }

    public static CppComparison Compare(string exePath, AlgorithmKind kind, IReadOnlyList<int> references, int frameCount)
    {
        var cs = Simulation.Run(kind, references, frameCount);
        string tempFile = Path.Combine(Path.GetTempPath(), $"pagesim_{Guid.NewGuid():N}.txt");
        try
        {
            File.WriteAllText(tempFile, string.Join(' ', references));
            var psi = new ProcessStartInfo(exePath)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Path.GetDirectoryName(exePath)!,
            };
            psi.ArgumentList.Add(tempFile);
            psi.ArgumentList.Add(frameCount.ToString());
            psi.ArgumentList.Add(AlgorithmInfo.Of(kind).CliName);

            using var process = Process.Start(psi) ?? throw new InvalidOperationException("C++ simülatörü başlatılamadı.");
            var stderrTask = process.StandardError.ReadToEndAsync();
            string stdout = process.StandardOutput.ReadToEnd();
            if (!process.WaitForExit(10_000))
            {
                process.Kill();
                throw new TimeoutException("C++ simülatörü 10 saniyede yanıt vermedi.");
            }
            string stderr = stderrTask.Result;
            if (process.ExitCode != 0)
                throw new InvalidOperationException($"C++ simülatörü hata verdi: {stderr.Trim()}");

            var matches = StepLine().Matches(stdout);
            int cppFaults = 0, cppHits = 0;
            string? diff = null;
            if (matches.Count != cs.Steps.Count)
                diff = $"Adım sayısı farklı: C++ {matches.Count}, C# {cs.Steps.Count}";

            for (int i = 0; i < matches.Count; i++)
            {
                var m = matches[i];
                bool hit = m.Groups[4].Value == "HIT";
                if (hit) cppHits++; else cppFaults++;
                if (diff is not null || i >= cs.Steps.Count) continue;

                var step = cs.Steps[i];
                string csFrames = string.Join(", ", step.After.Select(f => f.IsEmpty ? "-" : f.PageId.ToString()));
                string cppFrames = m.Groups[3].Value.Trim();
                if (int.Parse(m.Groups[2].Value) != step.Page || hit != step.Info.Hit || cppFrames != csFrames)
                {
                    diff = $"Adım {i + 1}: C++ [{cppFrames}] {(hit ? "HIT" : "FAULT")} — C# [{csFrames}] {(step.Info.Hit ? "HIT" : "FAULT")}";
                }
            }

            bool ok = diff is null && cppFaults == cs.Faults && cppHits == cs.Hits;
            return new CppComparison(kind, ok, cppFaults, cppHits, cs.Faults, cs.Hits, matches.Count, diff);
        }
        finally
        {
            try { File.Delete(tempFile); } catch (IOException) { }
        }
    }
}
