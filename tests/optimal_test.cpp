#include "optimal.h"

#include <cassert>
#include <fstream>
#include <sstream>
#include <stdexcept>
#include <string>
#include <vector>

namespace {

void check(const std::vector<int>& references, int frame_count,
           int expected_faults, int expected_hits) {
    std::ostringstream output;
    OptimalReplacer simulator(references, frame_count, output);
    simulator.run();
    assert(simulator.get_page_faults() == expected_faults);
    assert(simulator.get_page_hits() == expected_hits);
    assert(output.str().find("Toplam Page Fault: " +
                             std::to_string(expected_faults) + "\n") !=
           std::string::npos);
}

} // namespace

int main() {
    // Exhaustive optimal costs for these reference strings are 7 and 9.
    check({1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5}, 3, 7, 5);
    check({1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5}, 4, 6, 6);
    check({7, 0, 1, 2, 0, 3, 0, 4, 2, 3, 0, 3, 2, 1, 2, 0, 1, 7, 0, 1},
          3, 9, 11);
    check({1, 1, 1}, 1, 1, 2);
    check({}, 3, 0, 0);

    std::ifstream input("data/input.txt");
    assert(input);
    std::vector<int> file_references;
    int page = 0;
    while (input >> page) {
        file_references.push_back(page);
    }
    assert(input.eof());
    check(file_references, 3, 7, 5);

    std::ostringstream output;
    OptimalReplacer simulator({1, 2, 3, 4}, 3, output);
    simulator.run();
    // Page 1 is never used again, so it is the stable tie-break victim.
    assert(output.str().find("Gelen: 4 | Cerceveler: [4, 2, 3]") !=
           std::string::npos);

    try {
        OptimalReplacer invalid({1}, 0, output);
        assert(false);
    } catch (const std::invalid_argument&) {
    }

    try {
        OptimalReplacer ordered({1, 2}, 2, output);
        ordered.access_page(2);
        assert(false);
    } catch (const std::invalid_argument&) {
    }

    try {
        OptimalReplacer negative({-1}, 2, output);
        assert(false);
    } catch (const std::invalid_argument&) {
    }
}
