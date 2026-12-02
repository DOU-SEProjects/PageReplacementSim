#include "optimal.h"
#include "input_parser.h"
#include "simulator.h"

#include <algorithm>
#include <cassert>
#include <sstream>
#include <stdexcept>
#include <string>
#include <vector>

namespace {

void check(const std::vector<int>& references, int frame_count,
           int expected_faults, int expected_hits) {
    std::ostringstream output;
    OptimalReplacer optimal(references, frame_count);
    const auto result = Simulator(references).run(optimal, output);
    assert(result.faults == expected_faults);
    assert(result.hits == expected_hits);
    const auto trace = output.str();
    // One line per access and exactly two summary lines, all from Simulator.
    assert(static_cast<std::size_t>(std::count(trace.begin(), trace.end(), '\n')) ==
           references.size() + 2);
    assert(trace.find("Toplam sayfa hatası: " + std::to_string(expected_faults) + "\n") !=
           std::string::npos);
}

} // namespace

int main() {
    const std::vector<int> belady{1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5};
    check(belady, 3, 7, 5);
    check(belady, 4, 6, 6);
    check(InputParser::parseFile("data/sample20.txt"), 3, 9, 11);
    check({1, 1, 1}, 1, 1, 2);
    check({}, 3, 0, 0);

    std::ostringstream output;
    const std::vector<int> tie{1, 2, 3, 4};
    OptimalReplacer optimal(tie, 3);
    Simulator(tie).run(optimal, output);
    // Page 1 is never used again, so it is the stable tie-break victim.
    assert(output.str().find("Gelen: 4 | Çerçeveler: [4, 2, 3]") !=
           std::string::npos);

    try {
        OptimalReplacer invalid({1}, 0);
        assert(false);
    } catch (const std::invalid_argument&) {
    }

    try {
        OptimalReplacer ordered({1, 2}, 2);
        ordered.access_page(2);
        assert(false);
    } catch (const std::invalid_argument&) {
    }

    try {
        OptimalReplacer negative({-1}, 2);
        assert(false);
    } catch (const std::invalid_argument&) {
    }
}
