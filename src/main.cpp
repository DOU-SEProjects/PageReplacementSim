#include "../include/input_parser.h"

#include <array>
#include <cstddef>
#include <exception>
#include <iostream>
#include <string>
#include <vector>

namespace {

const std::size_t FRAME_COUNT = 3;

void printFrames(const std::array<int, FRAME_COUNT>& frames,
                 const std::array<bool, FRAME_COUNT>& occupied) {
    std::cout << '[';
    for (std::size_t i = 0; i < FRAME_COUNT; ++i) {
        if (i != 0) {
            std::cout << ", ";
        }
        if (occupied[i]) {
            std::cout << frames[i];
        } else {
            std::cout << '-';
        }
    }
    std::cout << ']';
}

void runFifo(const std::vector<int>& references) {
    std::array<int, FRAME_COUNT> frames = {{0, 0, 0}};
    std::array<bool, FRAME_COUNT> occupied = {{false, false, false}};
    std::size_t nextVictim = 0;
    std::size_t faults = 0;
    std::size_t step = 0;

    for (std::vector<int>::const_iterator page = references.begin();
         page != references.end(); ++page) {
        ++step;
        bool hit = false;
        for (std::size_t i = 0; i < FRAME_COUNT; ++i) {
            if (occupied[i] && frames[i] == *page) {
                hit = true;
                break;
            }
        }

        if (!hit) {
            ++faults;
            std::size_t target = FRAME_COUNT;
            for (std::size_t i = 0; i < FRAME_COUNT; ++i) {
                if (!occupied[i]) {
                    target = i;
                    break;
                }
            }

            if (target == FRAME_COUNT) {
                target = nextVictim;
                nextVictim = (nextVictim + 1) % FRAME_COUNT;
            }
            frames[target] = *page;
            occupied[target] = true;
        }

        std::cout << "[Adım " << step << "] Gelen: " << *page << " | Çerçeveler: ";
        printFrames(frames, occupied);
        std::cout << " | Durum: " << (hit ? "HIT" : "FAULT") << '\n';
    }

    std::cout << "Toplam sayfa hatası: " << faults << '\n';
}

} // namespace

int main(int argc, char* argv[]) {
    if (argc > 2) {
        std::cerr << "Kullanim: " << argv[0] << " [girdi_dosyasi]\n";
        return 1;
    }

    const std::string inputFile = (argc == 2) ? argv[1] : "data/input.txt";
    try {
        const std::vector<int> references = InputParser::parseFile(inputFile);
        std::cout << "Basariyla okunan sayfa adedi: " << references.size() << '\n';
        runFifo(references);
    } catch (const std::exception& ex) {
        std::cerr << "[Girdi Hatasi] " << ex.what() << '\n';
        return 1;
    }

    return 0;
}
