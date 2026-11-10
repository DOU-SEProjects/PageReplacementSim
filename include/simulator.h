#pragma once
#include "page_replacement.h"
#include <iosfwd>
#include <vector>

struct SimulationResult {
    int faults;
    int hits;
};

// Calismayi yonetir; ikinci bir bellek veya algoritma uygulamasi tutmaz.
class Simulator {
    std::vector<int> references;
public:
    explicit Simulator(const std::vector<int>& pages);
    SimulationResult run(PageReplacer& algorithm, std::ostream& output) const;
};
