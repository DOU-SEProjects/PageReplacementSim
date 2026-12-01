namespace PageReplacementSim.Core;

public enum AlgorithmKind { Fifo, Lru, Optimal, Clock }

/// <summary>Arayüzde ve açıklamalarda kullanılan algoritma bilgileri.</summary>
public sealed record AlgorithmInfo(
    AlgorithmKind Kind,
    string Name,
    string FullName,
    string Rule,
    string Description,
    string CliName,
    string CppFiles,
    string Owner)
{
    public static readonly IReadOnlyList<AlgorithmInfo> All =
    [
        new(AlgorithmKind.Fifo, "FIFO", "First-In, First-Out",
            "İlk gelen ilk çıkar",
            "Belleğe en önce yüklenen sayfa çıkarılır. Sayfanın ne kadar kullanıldığına bakılmaz; isabet sırayı değiştirmez.",
            "fifo", "src/fifo.cpp · include/fifo.h", "Ahmet Efe"),
        new(AlgorithmKind.Lru, "LRU", "Least Recently Used",
            "En uzun süredir kullanılmayan çıkar",
            "Her erişimde sayfanın son kullanım zamanı güncellenir. Bellek dolunca son kullanımı en eski olan sayfa çıkarılır.",
            "lru", "src/lru.cpp · include/lru.h", "Melikenur"),
        new(AlgorithmKind.Optimal, "OPT", "Optimal (MIN / Belady)",
            "Gelecekte en geç kullanılacak çıkar",
            "Referans dizisinin tamamını bilir. Bir daha hiç kullanılmayacak ya da en geç kullanılacak sayfayı çıkarır. Gerçek sistemde uygulanamaz; karşılaştırma için alt sınırdır.",
            "opt", "src/optimal.cpp · include/optimal.h", "Kubilay"),
        new(AlgorithmKind.Clock, "CLOCK", "Clock (İkinci Şans)",
            "Referans biti 0 olanı çıkar",
            "Çerçeveler bir saat kadranı gibi dizilir. İbre, biti 1 olan sayfaya ikinci şans verir (biti 0 yapar), biti 0 olan ilk sayfayı çıkarır.",
            "clock", "src/clock.cpp · include/clock.h", "Sudenur"),
    ];

    public static AlgorithmInfo Of(AlgorithmKind kind) => All[(int)kind];
}

/// <summary>Bir adımın tüm görsel ve açıklama bilgisi.</summary>
public sealed class StepSnapshot
{
    /// <summary>1 tabanlı adım numarası.</summary>
    public required int Number { get; init; }
    public int Index => Number - 1;
    public required int Page { get; init; }
    public required AccessInfo Info { get; init; }
    public required FrameState[] Before { get; init; }
    public required FrameState[] After { get; init; }

    /// <summary>Bu adım dahil toplam fault / hit.</summary>
    public required int Faults { get; init; }
    public required int Hits { get; init; }

    /// <summary>FIFO: dolu çerçeveler, en eskiden en yeniye (adımdan sonra).</summary>
    public int[]? FifoQueue { get; init; }

    /// <summary>LRU: dolu çerçeveler, en eski kullanılandan en yeniye (adımdan sonra).</summary>
    public int[]? LruOrder { get; init; }

    /// <summary>OPT: her çerçevedeki sayfanın bu adımdan sonraki ilk kullanım indeksi (0 tabanlı) ya da null.</summary>
    public int?[]? OptNextUse { get; init; }

    /// <summary>Clock: adımdan sonra ibrenin gösterdiği çerçeve.</summary>
    public int ClockHand { get; init; } = -1;

    public required string Title { get; init; }
    public required IReadOnlyList<string> Details { get; init; }
}

/// <summary>Bir algoritmanın verilen dizi ve çerçeve sayısıyla tam çalıştırılması.</summary>
public sealed class Simulation
{
    private Simulation(AlgorithmKind kind, IReadOnlyList<int> references, int frameCount, List<StepSnapshot> steps)
    {
        Algorithm = kind;
        References = references;
        FrameCount = frameCount;
        Steps = steps;
    }

    public AlgorithmKind Algorithm { get; }
    public AlgorithmInfo Info => AlgorithmInfo.Of(Algorithm);
    public IReadOnlyList<int> References { get; }
    public int FrameCount { get; }
    public IReadOnlyList<StepSnapshot> Steps { get; }
    public int Faults => Steps.Count == 0 ? 0 : Steps[^1].Faults;
    public int Hits => Steps.Count == 0 ? 0 : Steps[^1].Hits;
    public double HitRatio => Steps.Count == 0 ? 0 : (double)Hits / Steps.Count;

    public static PageReplacer CreateReplacer(AlgorithmKind kind, IReadOnlyList<int> references, int frameCount) => kind switch
    {
        AlgorithmKind.Fifo => new FifoReplacer(frameCount),
        AlgorithmKind.Lru => new LruReplacer(frameCount),
        AlgorithmKind.Optimal => new OptimalReplacer(references, frameCount),
        AlgorithmKind.Clock => new ClockReplacer(frameCount),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    /// <summary>Yalnızca fault/hit sayısı gereken hızlı çalıştırma.</summary>
    public static (int Faults, int Hits) Count(AlgorithmKind kind, IReadOnlyList<int> references, int frameCount)
    {
        var replacer = CreateReplacer(kind, references, frameCount);
        foreach (int page in references) replacer.AccessPage(page);
        return (replacer.PageFaults, replacer.PageHits);
    }

    public static Simulation Run(AlgorithmKind kind, IReadOnlyList<int> references, int frameCount)
    {
        var replacer = CreateReplacer(kind, references, frameCount);
        var steps = new List<StepSnapshot>(references.Count);

        for (int i = 0; i < references.Count; i++)
        {
            int page = references[i];
            var before = replacer.Frames.Select(f => f.ToState()).ToArray();
            var info = replacer.AccessPage(page);
            var after = replacer.Frames.Select(f => f.ToState()).ToArray();

            int[]? fifoQueue = (replacer as FifoReplacer)?.QueueOrder();
            int[]? lruOrder = replacer is LruReplacer
                ? Enumerable.Range(0, after.Length).Where(f => !after[f].IsEmpty).OrderBy(f => after[f].LastUsed).ToArray()
                : null;
            int?[]? optNext = replacer is OptimalReplacer opt
                ? after.Select(f => f.IsEmpty ? null : opt.NextUseOf(f.PageId, i + 1)).ToArray()
                : null;
            int hand = (replacer as ClockReplacer)?.Hand ?? -1;

            var (title, details) = Explainer.Explain(kind, i, page, info, before, after);
            steps.Add(new StepSnapshot
            {
                Number = i + 1,
                Page = page,
                Info = info,
                Before = before,
                After = after,
                Faults = replacer.PageFaults,
                Hits = replacer.PageHits,
                FifoQueue = fifoQueue,
                LruOrder = lruOrder,
                OptNextUse = optNext,
                ClockHand = hand,
                Title = title,
                Details = details,
            });
        }

        return new Simulation(kind, references, frameCount, steps);
    }
}

/// <summary>Her adım için Türkçe, sunumda okunabilecek açıklama üretir.</summary>
public static class Explainer
{
    public static string FrameName(int index) => $"Çerçeve {index + 1}";

    public static (string Title, IReadOnlyList<string> Details) Explain(
        AlgorithmKind kind, int index, int page, AccessInfo info, FrameState[] before, FrameState[] after)
    {
        var d = new List<string>();
        if (info.Hit)
        {
            string title = $"Sayfa {page} zaten bellekte → HIT";
            d.Add($"Sayfa {page}, {FrameName(info.FrameIndex)} içinde bulundu. Diskten okumaya gerek yok.");
            switch (kind)
            {
                case AlgorithmKind.Fifo:
                    d.Add("FIFO'da isabet yükleme sırasını değiştirmez; kuyruk aynı kalır.");
                    break;
                case AlgorithmKind.Lru:
                    d.Add($"Son kullanım zamanı t={after[info.FrameIndex].LastUsed} olarak güncellendi; artık en yakın zamanda kullanılan sayfa bu.");
                    break;
                case AlgorithmKind.Optimal:
                    d.Add("Bellek değişmedi.");
                    break;
                case AlgorithmKind.Clock:
                    d.Add(before[info.FrameIndex].Reference
                        ? "Referans biti zaten 1; ibre yerinde kalır."
                        : "Referans biti 0 → 1 yapıldı (sayfa kullanıldı). İbre yerinde kalır.");
                    break;
            }
            return (title, d);
        }

        string faultTitle = $"Sayfa {page} bellekte yok → PAGE FAULT";

        if (info.UsedEmptyFrame)
        {
            d.Add($"Boş çerçeve var: sayfa {page}, {FrameName(info.FrameIndex)}'e yerleştirildi. Hiçbir sayfa çıkarılmadı.");
            if (kind == AlgorithmKind.Lru)
                d.Add($"Son kullanım zamanı t={after[info.FrameIndex].LastUsed}.");
            if (kind == AlgorithmKind.Clock)
                d.Add($"Yeni sayfanın referans biti 1 yapıldı, ibre {FrameName(info.ClockHandAfter)}'e ilerledi.");
            if (kind == AlgorithmKind.Fifo)
                d.Add("Sayfa kuyruğun sonuna eklendi.");
            return (faultTitle, d);
        }

        int victim = info.EvictedPage!.Value;
        switch (kind)
        {
            case AlgorithmKind.Fifo:
                d.Add("Bellek dolu. FIFO, belleğe en önce yüklenen sayfayı çıkarır.");
                d.Add($"Kuyruğun başındaki sayfa {victim} ({FrameName(info.FrameIndex)}) çıkarıldı.");
                d.Add($"Sayfa {page} onun yerine yüklendi ve kuyruğun sonuna eklendi.");
                break;

            case AlgorithmKind.Lru:
                d.Add("Bellek dolu. LRU, en uzun süredir kullanılmayan sayfayı çıkarır.");
                d.Add("Son kullanımlar: " + string.Join(", ",
                    before.Where(f => !f.IsEmpty).OrderBy(f => f.LastUsed).Select(f => $"{f.PageId} → t={f.LastUsed}")));
                d.Add($"En eski kullanılan sayfa {victim} (t={before[info.FrameIndex].LastUsed}) çıkarıldı; yerine sayfa {page} yüklendi (t={after[info.FrameIndex].LastUsed}).");
                break;

            case AlgorithmKind.Optimal:
                d.Add("Bellek dolu. Optimal, gelecekte en geç kullanılacak sayfayı çıkarır.");
                foreach (var c in info.OptCandidates)
                {
                    d.Add(c.NextUse is int n
                        ? $"Sayfa {c.PageId} → adım {n + 1}'de tekrar lazım ({n - index} adım sonra)"
                        : $"Sayfa {c.PageId} → bir daha hiç kullanılmayacak");
                }
                d.Add($"Sayfa {victim} çıkarıldı; yerine sayfa {page} yüklendi.");
                break;

            case AlgorithmKind.Clock:
                d.Add($"Bellek dolu. İbre {FrameName(info.ClockHandBefore)}'den taramaya başladı.");
                foreach (int f in info.ClearedFrames)
                    d.Add($"{FrameName(f)} (sayfa {before[f].PageId}): bit 1 → 0 yapıldı, ikinci şans verildi.");
                d.Add($"{FrameName(info.FrameIndex)} (sayfa {victim}): bit 0 → kurban seçildi.");
                d.Add($"Sayfa {page} yüklendi (bit = 1), ibre {FrameName(info.ClockHandAfter)}'e ilerledi.");
                break;
        }
        return (faultTitle, d);
    }
}

/// <summary>Bir algoritmada çerçeve sayısı artarken fault sayısının da arttığı nokta.</summary>
public sealed record BeladyAnomaly(AlgorithmKind Algorithm, int FromFrames, int FromFaults, int ToFaults)
{
    public int ToFrames => FromFrames + 1;
}

/// <summary>Deney 2: 1..N çerçeve için tüm algoritmaların fault sayıları.</summary>
public static class FrameAnalysis
{
    /// <summary>Sonuç[k-1] = k çerçevedeki fault sayısı.</summary>
    public static int[] FaultsByFrameCount(AlgorithmKind kind, IReadOnlyList<int> references, int maxFrames) =>
        Enumerable.Range(1, maxFrames).Select(f => Simulation.Count(kind, references, f).Faults).ToArray();

    public static List<BeladyAnomaly> FindAnomalies(AlgorithmKind kind, int[] faultsByFrames)
    {
        var list = new List<BeladyAnomaly>();
        for (int k = 1; k < faultsByFrames.Length; k++)
            if (faultsByFrames[k] > faultsByFrames[k - 1])
                list.Add(new BeladyAnomaly(kind, k, faultsByFrames[k - 1], faultsByFrames[k]));
        return list;
    }
}
