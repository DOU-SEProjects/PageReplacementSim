#ifndef PAGE_REPLACEMENT_H
#define PAGE_REPLACEMENT_H

#include <vector>
#include <string>
#include <stdexcept>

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
        if (frames <= 0) {
            throw std::invalid_argument("Cerceve sayisi pozitif olmali.");
        }
        this->frames.resize(frames);
    }
    virtual ~PageReplacer() = default;

    // Her sayfa talebinde çalışacak fonksiyon
    virtual void access_page(int page_id) = 0;

    int get_page_faults() const { return page_faults; }
    int get_page_hits() const { return page_hits; }
    const std::vector<Frame>& get_frames() const { return frames; }
};

#endif // PAGE_REPLACEMENT_H
