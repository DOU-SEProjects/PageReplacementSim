#include "fifo.h"
#include "simulator.h"
#include "input_parser.h"
#include <sstream>
#include <stdexcept>

void check(bool condition) {
    if (!condition) throw std::runtime_error("Test basarisiz");
}
template<class F> void rejects(F action) {
    bool rejected = false;
    try { action(); } catch (const std::invalid_argument&) { rejected = true; }
    check(rejected);
}
int main() {
    const auto pages = InputParser::parseString("1,2 3\n4 1 2 5 1 2 3 4 5");
    const Simulator simulation(pages);
    FIFOReplacer three(3), four(4);
    std::ostringstream output;
    auto result = simulation.run(three, output);
    check(result.faults == 9 && result.hits == 3);
    result = simulation.run(four, output);
    check(result.faults == 10 && result.hits == 2);
    rejects([&] { simulation.run(three, output); });
    check(three.get_page_faults() == 9 && three.get_page_hits() == 3);
    check(output.str().find("[Adım 12]") != std::string::npos);
    const Simulator repeated({0,0,1,1,0});
    FIFOReplacer one(1);
    result = repeated.run(one, output);
    check(result.faults == 3 && result.hits == 2);
    FIFOReplacer empty(2);
    result = Simulator({}).run(empty, output);
    check(result.faults == 0 && result.hits == 0);
    rejects([] { Simulator invalid({1,-1,2}); });
    rejects([] { FIFOReplacer invalid(0); });
    rejects([&] { one.access_page(-1); });
    for (const auto text : {"-1", "1x", "2147483648"})
        rejects([&] { InputParser::parseString(text); });
}
