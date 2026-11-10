#include "clock.h"
#include "simulator.h"
#include <algorithm>
#include <deque>
#include <sstream>
#include <stdexcept>
#include <utility>

void check(bool condition) {
    if (!condition) throw std::runtime_error("Clock testi basarisiz");
}

template<class F> void rejects(F action) {
    bool rejected = false;
    try { action(); } catch (const std::invalid_argument&) { rejected = true; }
    check(rejected);
}

void verify(const std::vector<int>& pages, int capacity) {
    ClockReplacer clock(capacity);
    // Halka/ibre yerine ikinci sans kuyrugu ile bagimsiz karsilastirma.
    std::deque<std::pair<int,bool>> queue;
    int faults = 0, hits = 0;
    for (int page : pages) {
        auto found = std::find_if(queue.begin(), queue.end(),
                                  [page](const auto& entry) { return entry.first == page; });
        if (found != queue.end()) {
            ++hits;
            found->second = true;
        } else {
            ++faults;
            if (queue.size() == static_cast<std::size_t>(capacity)) {
                while (queue.front().second) {
                    auto entry = queue.front();
                    queue.pop_front();
                    entry.second = false;
                    queue.push_back(entry);
                }
                queue.pop_front();
            }
            queue.emplace_back(page, true);
        }
        clock.access_page(page);
        check(clock.get_page_faults() == faults && clock.get_page_hits() == hits);
        std::size_t occupied = 0;
        for (const auto& frame : clock.get_frames()) {
            if (frame.page_id == -1) continue;
            ++occupied;
            auto expected = std::find_if(queue.begin(), queue.end(), [&](const auto& entry) {
                return entry.first == frame.page_id;
            });
            check(expected != queue.end() && expected->second == frame.reference);
        }
        check(occupied == queue.size());
    }
}

int main() {
    verify({7,0,1,2,0,3,0,4,2,3}, 3);
    ClockReplacer sample(3);
    for (int page : {7,0,1,2,0,3,0,4,2,3}) sample.access_page(page);
    check(sample.get_page_faults() == 7 && sample.get_page_hits() == 3);
    ClockReplacer secondChance(3);
    for (int page : {1,2,3,4,2,5}) secondChance.access_page(page);
    const auto& frames = secondChance.get_frames();
    check(frames[0].page_id == 4 && frames[1].page_id == 2 && frames[2].page_id == 5);
    check(frames[0].reference && !frames[1].reference && frames[2].reference);
    verify({0,0,1,1,0}, 1);
    rejects([] { ClockReplacer invalid(0); });
    rejects([] { ClockReplacer invalid(-1); });
    const int faults = sample.get_page_faults();
    rejects([&] { sample.access_page(-1); });
    check(sample.get_page_faults() == faults);
    std::ostringstream output;
    ClockReplacer shared(3);
    const std::vector<int> pages{7,0,1,2,0,3,0,4,2,3};
    const auto result = Simulator(pages).run(shared, output);
    check(result.faults == 7 && result.hits == 3);
    const auto trace = output.str();
    check(static_cast<std::size_t>(std::count(trace.begin(), trace.end(), '\n')) == pages.size() + 2);
    // 4 farkli sayfa, 0..6 uzunluk, 1..4 cerceve: 21844 kombinasyon.
    for (int length = 0; length <= 6; ++length) {
        int combinations = 1;
        for (int i = 0; i < length; ++i) combinations *= 4;
        for (int sequence = 0; sequence < combinations; ++sequence) {
            std::vector<int> references;
            int encoded = sequence;
            for (int i = 0; i < length; ++i) { references.push_back(encoded % 4); encoded /= 4; }
            for (int capacity = 1; capacity <= 4; ++capacity) verify(references, capacity);
        }
    }
}
