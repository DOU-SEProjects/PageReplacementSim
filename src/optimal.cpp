#include "optimal.h"

#include <stdexcept>

OptimalReplacer::OptimalReplacer(const std::vector<int>& references, int frameCount)
    : PageReplacer(frameCount), references_(references) {
    for (int page : references_) {
        if (page < 0) {
            throw std::invalid_argument("Sayfa numarasi negatif olamaz.");
        }
    }
}

std::size_t OptimalReplacer::choose_victim() const {
    std::size_t victim = 0;
    std::size_t farthest_use = 0;

    for (std::size_t frame = 0; frame < frames.size(); ++frame) {
        std::size_t next_use = references_.size();
        for (std::size_t future = next_reference_ + 1;
             future < references_.size(); ++future) {
            if (references_[future] == frames[frame].page_id) {
                next_use = future;
                break;
            }
        }

        // An unused page is always a valid victim. Keep the first one so
        // ties produce a stable, predictable trace.
        if (next_use == references_.size()) {
            return frame;
        }
        if (next_use > farthest_use) {
            farthest_use = next_use;
            victim = frame;
        }
    }
    return victim;
}

void OptimalReplacer::access_page(int page_id) {
    if (next_reference_ >= references_.size() ||
        references_[next_reference_] != page_id) {
        throw std::invalid_argument("OPT erisimleri referans dizisini izlemeli.");
    }

    bool hit = false;
    for (std::size_t i = 0; i < frames.size(); ++i) {
        if (frames[i].page_id == page_id) {
            hit = true;
            break;
        }
    }

    if (hit) {
        ++page_hits;
    } else {
        ++page_faults;
        std::size_t target = frames.size();
        for (std::size_t i = 0; i < frames.size(); ++i) {
            if (frames[i].page_id == -1) {
                target = i;
                break;
            }
        }
        if (target == frames.size()) {
            target = choose_victim();
        }
        frames[target].page_id = page_id;
    }

    ++next_reference_;
}
