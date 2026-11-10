#include "lru.h"
#include "simulator.h"

#include <algorithm>
#include <cassert>
#include <stdexcept>
#include <sstream>
#include <vector>

int main() {
    // 1. Temel LRU testi
    LRUReplacer lru(3);

    std::vector<int> pages = {7, 0, 1, 2, 0, 3, 0, 4, 2, 3};

    for (int page : pages) {
        lru.access_page(page);
    }

    assert(lru.get_page_faults() == 8);
    assert(lru.get_page_hits() == 2);

    // 2. En eski sayfanin degistirilmesi
    LRUReplacer replacement(3);

    for (int page : {1, 2, 3, 1, 4}) {
        replacement.access_page(page);
    }

    const auto& frames = replacement.get_frames();

    bool has1 = false;
    bool has2 = false;
    bool has3 = false;
    bool has4 = false;

    for (const auto& frame : frames) {
        if (frame.page_id == 1) has1 = true;
        if (frame.page_id == 2) has2 = true;
        if (frame.page_id == 3) has3 = true;
        if (frame.page_id == 4) has4 = true;
    }

    assert(has1 && !has2 && has3 && has4);

    // 3. Gecersiz sayfa numarasi testi
    bool rejected = false;

    try {
        lru.access_page(-1);
    } catch (const std::invalid_argument&) {
        rejected = true;
    }

    assert(rejected);

    // 4. Gecersiz cerceve sayisi testi
    rejected = false;

    try {
        LRUReplacer invalid(0);
    } catch (const std::invalid_argument&) {
        rejected = true;
    }

    assert(rejected);

    // 5. Ortak simulator testi
    LRUReplacer shared(3);
    std::ostringstream output;

    Simulator simulation(pages);
    const auto result = simulation.run(shared, output);

    assert(result.faults == 8);
    assert(result.hits == 2);

    return 0;
}
