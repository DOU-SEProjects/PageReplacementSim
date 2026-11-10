#include "page_replacement.h"
#include <stdexcept>
#include <type_traits>
#include <utility>

// Bu sinif bir algoritma degildir; yalnizca ortak arayuzu test eder.
class InterfaceProbe : public PageReplacer {
public:
    explicit InterfaceProbe(int count) : PageReplacer(count) {}
    void access_page(int) override {}
};

static_assert(std::is_abstract<PageReplacer>::value, "Ortak sinif soyut kalmali");
static_assert(std::has_virtual_destructor<PageReplacer>::value, "Sanal yikici korunmali");
static_assert(std::is_same<decltype(std::declval<const PageReplacer&>().get_frames()),
                           const std::vector<Frame>&>::value,
              "Bellek goruntusu salt okunur olmali");

int main() {
    const InterfaceProbe first(3), second(1);
    if (first.get_frames().size() != 3 || second.get_frames().size() != 1) return 1;
    if (first.get_page_faults() != 0 || first.get_page_hits() != 0) return 2;
    for (const auto& frame : first.get_frames()) {
        if (frame.page_id != -1 || frame.reference || frame.last_used != 0) return 3;
    }
    for (int count : {0, -1}) {
        bool rejected = false;
        try { InterfaceProbe invalid(count); }
        catch (const std::invalid_argument&) { rejected = true; }
        if (!rejected) return 4;
    }
}
