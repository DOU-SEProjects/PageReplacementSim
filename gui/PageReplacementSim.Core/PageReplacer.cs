namespace PageReplacementSim.Core;

/// <summary>
/// Bellekteki bir fiziksel çerçeve. C++ tarafındaki <c>struct Frame</c> ile aynı alanlara sahiptir
/// (include/page_replacement.h).
/// </summary>
public sealed class Frame
{
    /// <summary>Sayfa numarası; -1 ise çerçeve boştur.</summary>
    public int PageId { get; internal set; } = -1;

    /// <summary>Clock (İkinci Şans) algoritması için referans biti.</summary>
    public bool Reference { get; internal set; }

    /// <summary>LRU için son erişim zamanı.</summary>
    public int LastUsed { get; internal set; }

    public bool IsEmpty => PageId == -1;

    public FrameState ToState() => new(PageId, Reference, LastUsed);
}

/// <summary>Bir çerçevenin belirli bir andaki değişmez kopyası.</summary>
public readonly record struct FrameState(int PageId, bool Reference, int LastUsed)
{
    public bool IsEmpty => PageId == -1;
}

/// <summary>OPT kurban seçiminde değerlendirilen bir aday.</summary>
/// <param name="FrameIndex">Çerçeve indeksi (0 tabanlı).</param>
/// <param name="PageId">Çerçevedeki sayfa.</param>
/// <param name="NextUse">Referans dizisinde bir sonraki kullanım indeksi (0 tabanlı); hiç kullanılmayacaksa null.</param>
public readonly record struct OptCandidate(int FrameIndex, int PageId, int? NextUse);

/// <summary>Tek bir sayfa erişiminin ayrıntıları (görselleştirme ve açıklama için).</summary>
public sealed record AccessInfo
{
    public required bool Hit { get; init; }

    /// <summary>Hit ise sayfanın bulunduğu, fault ise sayfanın yüklendiği çerçeve (0 tabanlı).</summary>
    public required int FrameIndex { get; init; }

    /// <summary>Bellekten çıkarılan sayfa; boş çerçeve kullanıldıysa veya hit ise null.</summary>
    public int? EvictedPage { get; init; }

    public bool UsedEmptyFrame => !Hit && EvictedPage is null;

    /// <summary>Clock: taramada referans biti 1 → 0 yapılan (ikinci şans verilen) çerçeveler, sırasıyla.</summary>
    public IReadOnlyList<int> ClearedFrames { get; init; } = [];

    /// <summary>Clock: erişimden önce ve sonra ibrenin gösterdiği çerçeve.</summary>
    public int ClockHandBefore { get; init; } = -1;
    public int ClockHandAfter { get; init; } = -1;

    /// <summary>OPT: kurban seçilirken değerlendirilen adaylar.</summary>
    public IReadOnlyList<OptCandidate> OptCandidates { get; init; } = [];
}

/// <summary>
/// Tüm algoritmaların türediği ortak temel sınıf. C++ tarafındaki <c>PageReplacer</c> arayüzünün karşılığıdır.
/// </summary>
public abstract class PageReplacer
{
    protected readonly Frame[] frames;

    protected PageReplacer(int frameCount)
    {
        if (frameCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(frameCount), "Çerçeve sayısı pozitif olmalı.");
        frames = new Frame[frameCount];
        for (int i = 0; i < frameCount; i++) frames[i] = new Frame();
    }

    public int FrameCount => frames.Length;
    public int PageFaults { get; protected set; }
    public int PageHits { get; protected set; }
    public IReadOnlyList<Frame> Frames => frames;

    /// <summary>Her sayfa talebinde çalışır; hit/fault sayaçlarını ve çerçeveleri günceller.</summary>
    public abstract AccessInfo AccessPage(int pageId);

    protected static void EnsureValidPage(int pageId)
    {
        if (pageId < 0) throw new ArgumentException("Sayfa numarası negatif olamaz.", nameof(pageId));
    }

    protected int FindPage(int pageId)
    {
        for (int i = 0; i < frames.Length; i++)
            if (frames[i].PageId == pageId) return i;
        return -1;
    }

    protected int FindEmpty()
    {
        for (int i = 0; i < frames.Length; i++)
            if (frames[i].IsEmpty) return i;
        return -1;
    }
}
