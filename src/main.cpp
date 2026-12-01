#include "input_parser.h"
#include "fifo.h"
#include "optimal.h"
#include "clock.h"
#include "simulator.h"
#include <charconv>
#include <exception>
#include <iomanip>
#include <iostream>
#include <memory>
#include <sstream>
#include <string>

namespace {
std::unique_ptr<PageReplacer> makeAlgorithm(const std::string& name,
                                           const std::vector<int>& references,
                                           int frameCount) {
    if (name == "fifo") return std::make_unique<FIFOReplacer>(frameCount);
    if (name == "opt") return std::make_unique<OptimalReplacer>(references, frameCount);
    if (name == "clock") return std::make_unique<ClockReplacer>(frameCount);
    throw std::invalid_argument("Gecersiz algoritma. Secenekler: fifo, opt, clock, compare.");
}
}

int main(int argc, char* argv[]) {
    try {
        if (argc > 4) throw std::invalid_argument("Kullanim: simulator [girdi_dosyasi] [cerceve_sayisi] [fifo|opt|clock|compare]");
        const std::string inputFile = argc > 1 ? argv[1] : "data/input.txt";
        int frameCount = 3;
        if (argc > 2) {
            const std::string text = argv[2];
            const auto parsed = std::from_chars(text.data(), text.data() + text.size(), frameCount);
            if (parsed.ec != std::errc{} || parsed.ptr != text.data() + text.size() || frameCount <= 0)
                throw std::invalid_argument("Cerceve sayisi pozitif tam sayi olmali.");
        }
        const std::string algorithm = argc > 3 ? argv[3] : "fifo";
        if (algorithm != "fifo" && algorithm != "opt" && algorithm != "clock" && algorithm != "compare")
            throw std::invalid_argument("Gecersiz algoritma. Secenekler: fifo, opt, clock, compare.");
        const auto references = InputParser::parseFile(inputFile);
        std::cout << "Basariyla okunan sayfa adedi: " << references.size() << '\n';
        Simulator simulation(references);
        if (algorithm == "compare") {
            std::cout << std::left << std::setw(10) << "Algoritma"
                      << std::right << std::setw(12) << "Referans"
                      << std::setw(10) << "Cerceve"
                      << std::setw(9) << "Hit"
                      << std::setw(10) << "Fault"
                      << std::setw(12) << "Hit %"
                      << std::setw(12) << "Fault %" << '\n';
            for (const std::string name : {"fifo", "opt", "clock"}) {
                auto instance = makeAlgorithm(name, references, frameCount);
                std::ostringstream trace;
                const SimulationResult result = simulation.run(*instance, trace);
                const double count = static_cast<double>(references.size());
                const double hitRate = 100.0 * result.hits / count;
                const double faultRate = 100.0 * result.faults / count;
                std::cout << std::left << std::setw(10) << name
                          << std::right << std::setw(12) << references.size()
                          << std::setw(10) << frameCount
                          << std::setw(9) << result.hits
                          << std::setw(10) << result.faults
                          << std::setw(11) << std::fixed << std::setprecision(2) << hitRate << '%'
                          << std::setw(11) << faultRate << '%' << '\n';
            }
        } else {
            auto instance = makeAlgorithm(algorithm, references, frameCount);
            simulation.run(*instance, std::cout);
        }
    } catch (const std::exception& error) {
        std::cerr << "Hata: " << error.what() << '\n';
        return 1;
    }
    return 0;
}
