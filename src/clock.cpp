#include "clock.h"

// Bagimsiz Clock prototipinin ibre ve referans biti mantigi korunur.
void ClockReplacer::access_page(int page_id) {
    if (page_id < 0) throw std::invalid_argument("Sayfa numarasi negatif olamaz.");
    for (auto& frame : frames) {
        if (frame.page_id == page_id) {
            frame.reference = true;
            ++page_hits;
            return;
        }
    }
    ++page_faults;
    while (frames[hand].reference) {
        frames[hand].reference = false;
        hand = (hand + 1) % frames.size();
    }
    frames[hand].page_id = page_id;
    frames[hand].reference = true;
    hand = (hand + 1) % frames.size();
}
