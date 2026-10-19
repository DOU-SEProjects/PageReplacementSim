#include "../include/input_parser.h"

#include <iostream>
#include <fstream>
#include <sstream>
#include <stdexcept>
#include <cctype>
#include <algorithm>

bool InputParser::fileExists(const std::string& filePath) {
    if (filePath.empty()) {
        return false;
    }
    std::ifstream file(filePath);
    return file.good();
}

std::vector<int> InputParser::parseString(const std::string& content) {
    std::vector<int> referenceString;

    // Virgülleri boşluk ile değiştirerek ortak bir ayırıcı biçimine dönüştürüyoruz
    std::string sanitizedContent = content;
    for (char& ch : sanitizedContent) {
        if (ch == ',') {
            ch = ' ';
        }
    }

    std::istringstream stream(sanitizedContent);
    std::string token;

    while (stream >> token) {
        // Token içerisindeki her karakterin rakam olup olmadığını kontrol ediyoruz
        // (Negatif sayılar veya geçersiz semboller için validasyon)
        bool isNumber = !token.empty();
        for (size_t i = 0; i < token.length(); ++i) {
            if (!std::isdigit(static_cast<unsigned char>(token[i]))) {
                isNumber = false;
                break;
            }
        }

        if (!isNumber) {
            // Eğer negatif bir sayı verilmişse veya harf/özel karakter içeriyorsa:
            if (token[0] == '-' && token.length() > 1) {
                throw std::invalid_argument(
                    "Gecersiz girdi hatasi: Negatif sayfa numarasi kullanilamaz (" + token + ")."
                );
            }
            throw std::invalid_argument(
                "Gecersiz girdi hatasi: Sayfa numarasi yalnizca rakamlardan olusmalidir (" + token + ")."
            );
        }

        try {
            int pageNumber = std::stoi(token);
            if (pageNumber < 0) {
                throw std::invalid_argument(
                    "Gecersiz girdi hatasi: Negatif sayfa numarasi kabul edilmez (" + std::to_string(pageNumber) + ")."
                );
            }
            referenceString.push_back(pageNumber);
        } catch (const std::out_of_range&) {
            throw std::invalid_argument(
                "Gecersiz girdi hatasi: Sayfa numarasi izin verilen tamsayi araligini asiyor (" + token + ")."
            );
        }
    }

    if (referenceString.empty()) {
        throw std::runtime_error(
            "Bos girdi hatasi: Islenebilecek gecerli bir sayfa referans katari bulunamadi."
        );
    }

    return referenceString;
}

std::vector<int> InputParser::parseFile(const std::string& filePath) {
    if (filePath.empty()) {
        throw std::invalid_argument("Hata: Dosya yolu bos birakilamaz.");
    }

    std::ifstream file(filePath);
    if (!file.is_open()) {
        throw std::runtime_error(
            "Dosya okuma hatasi: Belirtilen girdi dosyasi bulunamadi veya acilamadi: '" + filePath + "'"
        );
    }

    // Dosya içeriğini bir string akışına okuyoruz
    std::stringstream buffer;
    buffer << file.rdbuf();
    std::string content = buffer.str();
    file.close();

    // Dosyanın tamamen boş olup olmadığını veya sadece boşluk karakterleri içerip içermediğini kontrol ediyoruz
    bool hasContent = false;
    for (char ch : content) {
        if (!std::isspace(static_cast<unsigned char>(ch)) && ch != ',') {
            hasContent = true;
            break;
        }
    }

    if (!hasContent) {
        throw std::runtime_error(
            "Dosya bos hatasi: '" + filePath + "' dosyasi bos veya gecerli veri icermiyor."
        );
    }

    try {
        return parseString(content);
    } catch (const std::invalid_argument& ex) {
        // Dosya adı bağlamını hata mesajına ekleyerek yeniden fırlatıyoruz
        throw std::invalid_argument(
            std::string("Dosya (" + filePath + ") icerisinde ") + ex.what()
        );
    } catch (const std::runtime_error& ex) {
        throw std::runtime_error(
            std::string("Dosya (" + filePath + ") icerisinde ") + ex.what()
        );
    }
}
