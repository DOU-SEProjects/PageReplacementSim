#include "fifo.h"

void FIFOReplacer::access_page(int page_id) {
    if (page_id < 0) throw std::invalid_argument("Sayfa numarasi negatif olamaz.");
    for (const auto& frame : frames) {
        if (frame.page_id == page_id) {
            ++page_hits;
            return;
        }
    }

    ++page_faults;
    std::size_t target = frames.size();
    for (std::size_t i = 0; i < frames.size(); ++i) {
        if (frames[i].page_id == -1) {
            target = i;
            break;
        }
    }
    if (target == frames.size()) {
        target = next_victim;
        next_victim = (next_victim + 1) % frames.size();
    }
    frames[target].page_id = page_id;
}
