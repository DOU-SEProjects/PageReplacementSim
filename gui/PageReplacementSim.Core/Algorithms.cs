namespace PageReplacementSim.Core;

/// <summary>FIFO — src/fifo.cpp ile aynı mantık: boş çerçeve yoksa döngüsel "next_victim" göstergesi.</summary>
public sealed class FifoReplacer(int frameCount) : PageReplacer(frameCount)
{
    private int nextVictim;

    /// <summary>Bellek dolunca çıkarılacak bir sonraki çerçeve.</summary>
    public int NextVictim => nextVictim;

    public override AccessInfo AccessPage(int pageId)
    {
        EnsureValidPage(pageId);
        int found = FindPage(pageId);
        if (found >= 0)
        {
            PageHits++;
            return new AccessInfo { Hit = true, FrameIndex = found };
        }

        PageFaults++;
        int target = FindEmpty();
        int? evicted = null;
        if (target < 0)
        {
            target = nextVictim;
            evicted = frames[target].PageId;
            nextVictim = (nextVictim + 1) % frames.Length;
        }
        frames[target].PageId = pageId;
        return new AccessInfo { Hit = false, FrameIndex = target, EvictedPage = evicted };
    }

    /// <summary>Dolu çerçeveler, en eski yüklenenden en yeniye doğru.</summary>
    public int[] QueueOrder()
    {
        var order = new List<int>(frames.Length);
        for (int k = 0; k < frames.Length; k++)
        {
            int i = (nextVictim + k) % frames.Length;
            if (!frames[i].IsEmpty) order.Add(i);
        }
        return [.. order];
    }
}

/// <summary>LRU — src/lru.cpp ile aynı mantık: her erişimde zaman artar, en küçük last_used kurban olur.</summary>
public sealed class LruReplacer(int frameCount) : PageReplacer(frameCount)
{
    private int currentTime;

    public int CurrentTime => currentTime;

    public override AccessInfo AccessPage(int pageId)
    {
        EnsureValidPage(pageId);
        currentTime++;

        int found = FindPage(pageId);
        if (found >= 0)
        {
            PageHits++;
            frames[found].LastUsed = currentTime;
            return new AccessInfo { Hit = true, FrameIndex = found };
        }

        PageFaults++;
        int empty = FindEmpty();
        if (empty >= 0)
        {
            frames[empty].PageId = pageId;
            frames[empty].LastUsed = currentTime;
            return new AccessInfo { Hit = false, FrameIndex = empty };
        }

        int victim = 0;
        for (int i = 1; i < frames.Length; i++)
            if (frames[i].LastUsed < frames[victim].LastUsed) victim = i;

        int evicted = frames[victim].PageId;
        frames[victim].PageId = pageId;
        frames[victim].LastUsed = currentTime;
        return new AccessInfo { Hit = false, FrameIndex = victim, EvictedPage = evicted };
    }
}

/// <summary>
/// Optimal (OPT/MIN) — src/optimal.cpp ile aynı mantık. Referans dizisinin tamamını bilir;
/// bellek doluysa gelecekte hiç kullanılmayacak (ilk bulunan) ya da en geç kullanılacak sayfayı çıkarır.
/// </summary>
public sealed class OptimalReplacer : PageReplacer
{
    private readonly int[] references;
    private int nextReference;

    public OptimalReplacer(IReadOnlyList<int> references, int frameCount) : base(frameCount)
    {
        foreach (int page in references) EnsureValidPage(page);
        this.references = [.. references];
    }

    /// <summary>Sıradaki erişimin referans dizisindeki indeksi.</summary>
    public int NextReference => nextReference;

    /// <summary><paramref name="fromIndex"/> ve sonrasında sayfanın ilk geçtiği indeks; yoksa null.</summary>
    public int? NextUseOf(int pageId, int fromIndex)
    {
        for (int i = fromIndex; i < references.Length; i++)
            if (references[i] == pageId) return i;
        return null;
    }

    public override AccessInfo AccessPage(int pageId)
    {
        if (nextReference >= references.Length || references[nextReference] != pageId)
            throw new InvalidOperationException("OPT erişimleri referans dizisini izlemeli.");

        int found = FindPage(pageId);
        AccessInfo info;
        if (found >= 0)
        {
            PageHits++;
            info = new AccessInfo { Hit = true, FrameIndex = found };
        }
        else
        {
            PageFaults++;
            int target = FindEmpty();
            if (target >= 0)
            {
                frames[target].PageId = pageId;
                info = new AccessInfo { Hit = false, FrameIndex = target };
            }
            else
            {
                var candidates = new OptCandidate[frames.Length];
                for (int i = 0; i < frames.Length; i++)
                    candidates[i] = new OptCandidate(i, frames[i].PageId, NextUseOf(frames[i].PageId, nextReference + 1));

                target = ChooseVictim(candidates);
                int evicted = frames[target].PageId;
                frames[target].PageId = pageId;
                info = new AccessInfo { Hit = false, FrameIndex = target, EvictedPage = evicted, OptCandidates = candidates };
            }
        }

        nextReference++;
        return info;
    }

    // C++ choose_victim ile aynı: hiç kullanılmayacak ilk çerçeve, yoksa en uzak gelecekteki kullanım.
    private static int ChooseVictim(OptCandidate[] candidates)
    {
        int victim = 0;
        int farthest = 0;
        foreach (var c in candidates)
        {
            if (c.NextUse is null) return c.FrameIndex;
            if (c.NextUse.Value > farthest)
            {
                farthest = c.NextUse.Value;
                victim = c.FrameIndex;
            }
        }
        return victim;
    }
}

/// <summary>
/// Clock (İkinci Şans) — src/clock.cpp ile aynı mantık: ibre referans biti 1 olan çerçevelerin bitini 0 yapıp
/// ilerler, biti 0 olan ilk çerçeveye yeni sayfayı yerleştirir.
/// </summary>
public sealed class ClockReplacer(int frameCount) : PageReplacer(frameCount)
{
    private int hand;

    public int Hand => hand;

    public override AccessInfo AccessPage(int pageId)
    {
        EnsureValidPage(pageId);
        int found = FindPage(pageId);
        if (found >= 0)
        {
            frames[found].Reference = true;
            PageHits++;
            return new AccessInfo { Hit = true, FrameIndex = found, ClockHandBefore = hand, ClockHandAfter = hand };
        }

        PageFaults++;
        int handBefore = hand;
        var cleared = new List<int>();
        while (frames[hand].Reference)
        {
            frames[hand].Reference = false;
            cleared.Add(hand);
            hand = (hand + 1) % frames.Length;
        }

        int target = hand;
        int? evicted = frames[target].IsEmpty ? null : frames[target].PageId;
        frames[target].PageId = pageId;
        frames[target].Reference = true;
        hand = (hand + 1) % frames.Length;

        return new AccessInfo
        {
            Hit = false,
            FrameIndex = target,
            EvictedPage = evicted,
            ClearedFrames = cleared,
            ClockHandBefore = handBefore,
            ClockHandAfter = hand,
        };
    }
}
