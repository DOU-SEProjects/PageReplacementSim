#include <iostream>
#include <fstream>
#include <vector>
#include <string>

int main(int argc, char* argv[]) {
    std::cout << "========================================" << std::endl;
    std::cout << "   BIM 361 - Sayfa Degistirme Simulatoru" << std::endl;
    std::cout << "========================================" << std::endl;

    std::string filename = "data/input.txt";
    if (argc > 1) {
        filename = argv[1];
    }

    std::ifstream file(filename);
    if (!file.is_open()) {
        std::cerr << "Hata: Girdi dosyasi acilamadi: " << filename << std::endl;
        return 1;
    }

    std::cout << "[INFO] Girdi dosyasi basariyla okundu: " << filename << std::endl;
    std::cout << "[INFO] Referans Dizisi: ";
    
    int page;
    std::vector<int> pages;
    while (file >> page) {
        pages.push_back(page);
        std::cout << page << " ";
    }
    std::cout << std::endl;
    file.close();

    std::cout << "[INFO] Toplam sayfa talebi: " << pages.size() << std::endl;
    std::cout << "[STATUS] Sprint 1 PoC ve Altyapi Hazir." << std::endl;

    return 0;
}
