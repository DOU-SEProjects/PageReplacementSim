#include "input_parser.h"
#include "fifo.h"
#include "lru.h"
#include "optimal.h"
#include "clock.h"
#include "simulator.h"
#include <charconv>
#include <exception>
#include <iostream>
#include <string>

int main(int argc, char* argv[]) {
    try {
        if (argc > 4) throw std::invalid_argument("Kullanim: simulator [girdi_dosyasi] [cerceve_sayisi] [fifo|opt|clock|lru]");
        const std::string inputFile = argc > 1 ? argv[1] : "data/input.txt";
        int frameCount = 3;
        if (argc > 2) {
            const std::string text = argv[2];
            const auto parsed = std::from_chars(text.data(), text.data() + text.size(), frameCount);
            if (parsed.ec != std::errc{} || parsed.ptr != text.data() + text.size() || frameCount <= 0)
                throw std::invalid_argument("Cerceve sayisi pozitif tam sayi olmali.");
        }
        const std::string algorithm = argc > 3 ? argv[3] : "fifo";
        if (algorithm != "fifo" && algorithm != "opt" &&
            algorithm != "clock" && algorithm != "lru")
            throw std::invalid_argument("Gecersiz algoritma. Secenekler: fifo, opt, clock, lru.");
        const auto references = InputParser::parseFile(inputFile);
        std::cout << "Basariyla okunan sayfa adedi: " << references.size() << '\n';
        Simulator simulation(references);
        if (algorithm == "opt") {
            OptimalReplacer optimal(references, frameCount);
            simulation.run(optimal, std::cout);
        } else if (algorithm == "clock") {
    ClockReplacer clock(frameCount);
    simulation.run(clock, std::cout);
} else if (algorithm == "lru") {
    LRUReplacer lru(frameCount);
    simulation.run(lru, std::cout);
} else {
    FIFOReplacer fifo(frameCount);
    simulation.run(fifo, std::cout);
}
    } catch (const std::exception& error) {
        std::cerr << "Hata: " << error.what() << '\n';
        return 1;
    }
    return 0;
}
