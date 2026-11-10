#include "simulator.h"
#include <ostream>

Simulator::Simulator(const std::vector<int>& pages) : references(pages) {
    for (int page : references) {
        if (page < 0) throw std::invalid_argument("Sayfa numarasi negatif olamaz.");
    }
}

SimulationResult Simulator::run(PageReplacer& algorithm, std::ostream& output) const {
    if (algorithm.get_page_faults() != 0 || algorithm.get_page_hits() != 0)
        throw std::invalid_argument("Her deney icin yeni bir algoritma nesnesi gerekli.");
    for (std::size_t step = 0; step < references.size(); ++step) {
        const int before = algorithm.get_page_faults();
        algorithm.access_page(references[step]);
        output << "[Adım " << step + 1 << "] Gelen: " << references[step] << " | Çerçeveler: [";
        const auto& frames = algorithm.get_frames();
        for (std::size_t i = 0; i < frames.size(); ++i) {
            if (i != 0) output << ", ";
            if (frames[i].page_id == -1) output << '-';
            else output << frames[i].page_id;
        }
        output << "] | Durum: " << (algorithm.get_page_faults() == before ? "HIT" : "FAULT") << '\n';
    }
    const SimulationResult result{algorithm.get_page_faults(), algorithm.get_page_hits()};
    output << "Toplam sayfa isabeti: " << result.hits << '\n';
    output << "Toplam sayfa hatası: " << result.faults << '\n';
    return result;
}
