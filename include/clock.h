#pragma once
#include "page_replacement.h"
#include <cstddef>

class ClockReplacer : public PageReplacer {
    std::size_t hand = 0;
public:
    explicit ClockReplacer(int count) : PageReplacer(count) {}
    void access_page(int page_id) override;
};
