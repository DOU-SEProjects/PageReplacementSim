using PageReplacementSim.Core;

// C# görselleştirici çekirdeğinin C++ projesiyle aynı sonuçları verdiğini doğrular.
// Çalıştırma: dotnet run --project gui/PageReplacementSim.Tests

int passed = 0, failed = 0;

void Check(bool condition, string name)
{
    if (condition) { passed++; }
    else { failed++; Console.WriteLine($"  BAŞARISIZ: {name}"); }
}

void Expect<T>(T actual, T expected, string name) where T : IEquatable<T> =>
    Check(actual.Equals(expected), $"{name} — beklenen {expected}, gelen {actual}");

void Throws<TEx>(Action action, string name) where TEx : Exception
{
    try { action(); Check(false, $"{name} — hata bekleniyordu"); }
    catch (TEx) { Check(true, name); }
}

int[] belady = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5];
int[] sample20 = [7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1];

// 1) docs/algorithm_comparison.md tablosu (Belady dizisi, 1–7 çerçeve)
Console.WriteLine("docs/algorithm_comparison.md tablosu...");
var table = new Dictionary<AlgorithmKind, int[]>
{
    [AlgorithmKind.Fifo] = [12, 12, 9, 10, 5, 5, 5],
    [AlgorithmKind.Lru] = [12, 12, 10, 8, 5, 5, 5],
    [AlgorithmKind.Optimal] = [12, 9, 7, 6, 5, 5, 5],
    [AlgorithmKind.Clock] = [12, 12, 9, 10, 5, 5, 5],
};
foreach (var (kind, expected) in table)
{
    var actual = FrameAnalysis.FaultsByFrameCount(kind, belady, 7);
    for (int f = 0; f < 7; f++) Expect(actual[f], expected[f], $"{kind} {f + 1} çerçeve");
}

// 2) README ve C++ birim testlerindeki değerler
Console.WriteLine("README ve C++ test değerleri...");
Expect(Simulation.Count(AlgorithmKind.Fifo, belady, 3), (9, 3), "FIFO Belady 3");
Expect(Simulation.Count(AlgorithmKind.Fifo, sample20, 3), (15, 5), "FIFO sample20 3");
Expect(Simulation.Count(AlgorithmKind.Optimal, belady, 3), (7, 5), "OPT Belady 3");
Expect(Simulation.Count(AlgorithmKind.Optimal, belady, 4), (6, 6), "OPT Belady 4");
Expect(Simulation.Count(AlgorithmKind.Optimal, sample20, 3).Faults, 9, "OPT sample20 3");
Expect(Simulation.Count(AlgorithmKind.Lru, new[] { 7, 0, 1, 2, 0, 3, 0, 4, 2, 3 }, 3), (8, 2), "LRU tests/lru_test.cpp");
{
    var lru = new LruReplacer(3);
    foreach (int p in new[] { 1, 2, 3, 1, 4 }) lru.AccessPage(p);
    var pages = lru.Frames.Select(f => f.PageId).ToHashSet();
    Check(pages.SetEquals([1, 3, 4]), "LRU en eskiyi (2) çıkarır");
}

// 3) Belady anomalisi tespiti
var anomalies = FrameAnalysis.FindAnomalies(AlgorithmKind.Fifo, FrameAnalysis.FaultsByFrameCount(AlgorithmKind.Fifo, belady, 7));
Check(anomalies.Count == 1 && anomalies[0] is { FromFrames: 3, FromFaults: 9, ToFaults: 10 }, "FIFO 3→4 anomalisi bulunur");
Check(FrameAnalysis.FindAnomalies(AlgorithmKind.Optimal, FrameAnalysis.FaultsByFrameCount(AlgorithmKind.Optimal, belady, 7)).Count == 0, "OPT'de anomali yok");

// 4) Clock: tests/clock_test.cpp'deki bağımsız ikinci şans kuyruğu modeliyle karşılaştırma
Console.WriteLine("Clock ikinci şans modeli...");
var rng = new Random(361);
for (int trial = 0; trial < 300; trial++)
{
    int capacity = rng.Next(1, 6);
    var pages = Enumerable.Range(0, rng.Next(1, 40)).Select(_ => rng.Next(0, 8)).ToArray();
    var clock = new ClockReplacer(capacity);
    var queue = new List<(int Page, bool Ref)>();
    int faults = 0, hits = 0;
    bool ok = true;
    foreach (int page in pages)
    {
        int found = queue.FindIndex(e => e.Page == page);
        if (found >= 0) { hits++; queue[found] = (page, true); }
        else
        {
            faults++;
            if (queue.Count == capacity)
            {
                while (queue[0].Ref) { var e = queue[0]; queue.RemoveAt(0); queue.Add((e.Page, false)); }
                queue.RemoveAt(0);
            }
            queue.Add((page, true));
        }
        clock.AccessPage(page);
        ok &= clock.PageFaults == faults && clock.PageHits == hits;
        foreach (var f in clock.Frames.Where(f => !f.IsEmpty))
            ok &= queue.Any(e => e.Page == f.PageId && e.Ref == f.Reference);
    }
    Check(ok, $"Clock rastgele deneme {trial}");
}

// 5) Her adımda hit + fault = adım sayısı, kurban yalnızca bellek doluyken
foreach (var kind in Enum.GetValues<AlgorithmKind>())
{
    var sim = Simulation.Run(kind, sample20, 3);
    bool ok = sim.Steps.All(s => s.Faults + s.Hits == s.Number);
    ok &= sim.Steps.All(s => s.Info.EvictedPage is null || s.Before.All(f => !f.IsEmpty));
    ok &= sim.Steps.All(s => s.After[s.Info.FrameIndex].PageId == s.Page);
    Check(ok, $"{kind} adım tutarlılığı");
}

// 6) InputParser kuralları
Console.WriteLine("InputParser...");
Check(InputParser.ParseString("1,2, 3\t4\n5").SequenceEqual([1, 2, 3, 4, 5]), "virgül/boşluk/sekme ayraçları");
Throws<InputException>(() => InputParser.ParseString("1 -2 3"), "negatif sayı");
Throws<InputException>(() => InputParser.ParseString("1 a 3"), "harf");
Throws<InputException>(() => InputParser.ParseString("99999999999"), "taşma");
Throws<InputException>(() => InputParser.ParseString("  , , "), "boş girdi");
Throws<ArgumentOutOfRangeException>(() => new FifoReplacer(0), "0 çerçeve");
Throws<InvalidOperationException>(() => new OptimalReplacer([1, 2], 2).AccessPage(2), "OPT sırası");

// 7) Varsa gerçek C++ simülatörüyle adım adım karşılaştırma
string? root = CppValidator.FindRepoRoot(AppContext.BaseDirectory);
string? exe = root is null ? null : CppValidator.FindSimulatorExe(root);
if (exe is null)
{
    Console.WriteLine("C++ simulator.exe bulunamadı; C++ karşılaştırması atlandı.");
}
else
{
    Console.WriteLine($"C++ karşılaştırması: {exe}");
    var inputs = new List<int[]> { belady, sample20 };
    for (int i = 0; i < 6; i++) inputs.Add(Enumerable.Range(0, rng.Next(5, 30)).Select(_ => rng.Next(0, 9)).ToArray());
    foreach (var input in inputs)
        foreach (var kind in Enum.GetValues<AlgorithmKind>())
            for (int frames = 1; frames <= 7; frames++)
            {
                var cmp = CppValidator.Compare(exe, kind, input, frames);
                Check(cmp.Matches, $"C++ eşleşmesi {kind} {frames} çerçeve [{string.Join(' ', input)}]: {cmp.FirstDifference}");
            }
}

Console.WriteLine();
Console.WriteLine($"Sonuç: {passed} başarılı, {failed} başarısız");
return failed == 0 ? 0 : 1;
