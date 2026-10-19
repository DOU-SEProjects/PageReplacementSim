#ifndef PAGE_REPLACEMENT_H
#define PAGE_REPLACEMENT_H

#include <vector>
#include <string>

// Simülatör iskeletinde kullanılan sayfa çerçevesi.
struct PageFrame {
    int pageNumber = -1;
    bool occupied = false;
    int lastUsed = 0;
    bool referenceBit = false;
};

// Bellekteki her bir fiziksel çerçeveyi (frame) temsil eden yapı
struct Frame {
    int page_id;      // Sayfa numarası (-1 ise boş çerçeve)
    bool reference;   // Clock (İkinci Şans) algoritması için kullanım biti
    int last_used;    // LRU için son erişim zamanı

    Frame() : page_id(-1), reference(false), last_used(0) {}
};

// Tüm algoritmaların türeyeceği ortak temel sınıf (Arayüz)
class PageReplacer {
protected:
    int frame_count;              // Toplam çerçeve sayısı (örn: 3 veya 4)
    std::vector<Frame> frames;    // Fiziksel bellek çerçeveleri
    int page_faults;              // Toplam sayfa hatası (Page Fault) sayısı
    int page_hits;                // Toplam sayfa isabeti (Hit) sayısı

public:
    PageReplacer(int frames) : frame_count(frames), page_faults(0), page_hits(0) {
        this->frames.resize(frames);
    }
    virtual ~PageReplacer() = default;

    // Her sayfa talebinde çalışacak fonksiyon
    virtual void access_page(int page_id) = 0;

    int get_page_faults() const { return page_faults; }
    int get_page_hits() const { return page_hits; }
};

// Algoritma uygulamalarının ekleneceği ortak simülatör iskeleti.
class Simulator {
private:
    std::vector<PageFrame> frames;
    int frameCount;
    std::vector<int> pageReferences;

public:
    Simulator(const std::vector<int>& references, int count)
        : frames(count), frameCount(count), pageReferences(references) {}

    void runFIFO();
    void runLRU();
    void runOptimal();
    void runClock();
};

#endif // PAGE_REPLACEMENT_H
