#include "lru.h"

#include <stdexcept>

void LRUReplacer::access_page(int page_id) {
    if (page_id < 0) {
        throw std::invalid_argument("Sayfa numarasi negatif olamaz.");
    }

    ++current_time;

    // Sayfa bellekte varsa HIT
    for (auto& frame : frames) {
        if (frame.page_id == page_id) {
            ++page_hits;
            frame.last_used = current_time;
            return;
        }
    }

    // Sayfa bellekte yoksa PAGE FAULT
    ++page_faults;

    // Once bos cerceve ara
    for (auto& frame : frames) {
        if (frame.page_id == -1) {
            frame.page_id = page_id;
            frame.last_used = current_time;
            return;
        }
    }

    // Bellek doluysa en eski kullanilan sayfayi bul
    std::size_t victim = 0;

    for (std::size_t i = 1; i < frames.size(); ++i) {
        if (frames[i].last_used < frames[victim].last_used) {
            victim = i;
        }
    }

    // Secilen sayfayi yenisiyle degistir
    frames[victim].page_id = page_id;
    frames[victim].last_used = current_time;
}
