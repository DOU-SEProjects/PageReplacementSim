#include "optimal.h"

#include <ostream>
#include <stdexcept>

namespace {

int checked_frame_count(int count) {
    if (count <= 0) {
        throw std::invalid_argument("Frame count must be positive");
    }
    return count;
}

} // namespace

OptimalReplacer::OptimalReplacer(const std::vector<int>& references,
                                 int frameCount, std::ostream& output)
    : PageReplacer(checked_frame_count(frameCount)),
      references_(references), next_reference_(0), output_(output) {
    for (std::size_t i = 0; i < references_.size(); ++i) {
        if (references_[i] < 0) {
            throw std::invalid_argument("Page numbers must be non-negative");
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

void OptimalReplacer::print_step(int page_id, bool hit) const {
    output_ << "[Adim " << next_reference_ + 1 << "] Gelen: " << page_id
            << " | Cerceveler: [";
    for (std::size_t i = 0; i < frames.size(); ++i) {
        if (i != 0) {
            output_ << ", ";
        }
        if (frames[i].page_id == -1) {
            output_ << '-';
        } else {
            output_ << frames[i].page_id;
        }
    }
    output_ << "] | Durum: " << (hit ? "HIT" : "FAULT")
            << " | Toplam Page Fault: " << page_faults << '\n';
}

void OptimalReplacer::access_page(int page_id) {
    if (next_reference_ >= references_.size() ||
        references_[next_reference_] != page_id) {
        throw std::invalid_argument("Page accesses must follow the reference string");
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

    print_step(page_id, hit);
    ++next_reference_;
}

void OptimalReplacer::run() {
    while (next_reference_ < references_.size()) {
        access_page(references_[next_reference_]);
    }
    output_ << "Toplam Page Fault: " << page_faults << '\n';
}

void runOptimal(const std::vector<int>& references, int frameCount,
                std::ostream& output) {
    OptimalReplacer simulator(references, frameCount, output);
    simulator.run();
}
