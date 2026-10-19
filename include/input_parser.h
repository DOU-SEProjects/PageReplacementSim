#ifndef INPUT_PARSER_H
#define INPUT_PARSER_H

#include <string>
#include <vector>

/**
 * @file input_parser.h
 * @brief Sayfa Değiştirme Simülatörü - Girdi İşleme & Parser Modülü (3. Kişi Görevi)
 *
 * Bu modül, diskteki girdi dosyasını (örneğin data/input.txt) okuyarak;
 * boşluk, sekme (tab), yeni satır ve virgül gibi ayraçları temizler,
 * geçersiz karakter ve negatif sayfa numarası kontrollerini yapar
 * ve referans katarını dinamik bir std::vector<int> dizisine aktarır.
 */

class InputParser {
public:
    /**
     * @brief Belirtilen dosya yolundan sayfa referans katarını okur ve doğrular.
     * 
     * @param filePath Okunacak girdi dosyasının yolu (örn: "data/input.txt")
     * @return std::vector<int> Ayrıştırılmış ve doğrulanmış sayfa numaraları vektörü
     * @throws std::runtime_error Dosya açılamadığında veya dosya boş olduğunda fırlatılır.
     * @throws std::invalid_argument Geçersiz karakter veya negatif sayfa numarası tespit edildiğinde fırlatılır.
     */
    static std::vector<int> parseFile(const std::string& filePath);

    /**
     * @brief Ham metin (string) içeriğini ayrıştırır ve doğrular.
     * 
     * @param content Ayrıştırılacak referans katarı metni
     * @return std::vector<int> Ayrıştırılmış sayfa numaraları vektörü
     */
    static std::vector<int> parseString(const std::string& content);

    /**
     * @brief Belirtilen dosyanın var olup olmadığını ve okunabilirliğini kontrol eder.
     * 
     * @param filePath Kontrol edilecek dosya yolu
     * @return true Dosya mevcut ve okunabilir
     * @return false Dosya bulunamadı veya açılamıyor
     */
    static bool fileExists(const std::string& filePath);
};

#endif // INPUT_PARSER_H
