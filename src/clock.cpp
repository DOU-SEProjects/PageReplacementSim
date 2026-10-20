#include <iostream>
#include <vector>
#include <iomanip>

struct Frame {
    int pageNumber;
    int referenceBit;

    Frame() : pageNumber(-1), referenceBit(0) {}
};

/**
 * Clock (Second Chance) Sayfa Degistirme Simulasyonu
 */
void runClockSimulation(const std::vector<int>& pages, int frameCount) {
    std::vector<Frame> frames(frameCount);
    int pointer = 0; // Saat ibresi
    int pageFaults = 0;
    int pageHits = 0;

    std::cout << "\n==========================================" << std::endl;
    std::cout << "--- Clock (Second Chance) Simulasyonu ---" << std::endl;
    std::cout << "==========================================\n" << std::endl;

    for (size_t i = 0; i < pages.size(); ++i) {
        int currentPage = pages[i];
        bool isHit = false;

        // 1. HIT kontrolu
        for (int j = 0; j < frameCount; ++j) {
            if (frames[j].pageNumber == currentPage) {
                isHit = true;
                frames[j].referenceBit = 1;
                pageHits++;
                break;
            }
        }

        // 2. PAGE FAULT durumu
        if (!isHit) {
            pageFaults++;

            while (true) {
                if (frames[pointer].referenceBit == 0) {
                    frames[pointer].pageNumber = currentPage;
                    frames[pointer].referenceBit = 1;
                    pointer = (pointer + 1) % frameCount;
                    break;
                } else {
                    frames[pointer].referenceBit = 0;
                    pointer = (pointer + 1) % frameCount;
                }
            }
        }

        // Durum yazdirma
        std::cout << "Adim " << std::setw(2) << i + 1 
                  << " | Ref: " << currentPage << " -> " 
                  << (isHit ? "[ HIT  ]" : "[FAULT ]") << " | Bellek: [ ";
        for (int j = 0; j < frameCount; ++j) {
            if (frames[j].pageNumber != -1) {
                std::cout << frames[j].pageNumber << "(r:" << frames[j].referenceBit << ") ";
            } else {
                std::cout << "- ";
            }
        }
        std::cout << "] | Ibre: Frame " << pointer << std::endl;
    }

    std::cout << "\n------------------------------------------" << std::endl;
    std::cout << "Toplam Referans : " << pages.size() << std::endl;
    std::cout << "Toplam Hit      : " << pageHits << std::endl;
    std::cout << "Toplam Fault    : " << pageFaults << std::endl;
    std::cout << "------------------------------------------\n" << std::endl;
}

int main() {
    std::vector<int> samplePages = {7, 0, 1, 2, 0, 3, 0, 4, 2, 3};
    int frameCount = 3;

    runClockSimulation(samplePages, frameCount);

    return 0;
}