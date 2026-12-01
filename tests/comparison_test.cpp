#include "clock.h"
#include "fifo.h"
#include "optimal.h"
#include "simulator.h"

#include <sstream>
#include <stdexcept>
#include <vector>

void check(bool condition) {
    if (!condition) throw std::runtime_error("Karsilastirma testi basarisiz");
}

template <typename Algorithm>
void checkCounts(const std::vector<int>& references, Algorithm& algorithm,
                 int expectedFaults, int expectedHits) {
    std::ostringstream trace;
    const SimulationResult result = Simulator(references).run(algorithm, trace);
    check(result.hits + result.faults == static_cast<int>(references.size()));
    check(result.faults == expectedFaults && result.hits == expectedHits);
    check(algorithm.get_page_hits() == result.hits);
    check(algorithm.get_page_faults() == result.faults);
}

int main() {
    const std::vector<int> references{1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5};
    FIFOReplacer fifo(3);
    OptimalReplacer opt(references, 3);
    ClockReplacer clock(3);
    checkCounts(references, fifo, 9, 3);
    checkCounts(references, opt, 7, 5);
    checkCounts(references, clock, 9, 3);
}
