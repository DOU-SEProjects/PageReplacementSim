#pragma once
#include "page_replacement.h"
#include <cstddef>

// Ahmet Efe'nin FIFO prototipi ortak arayuze tasindi.
class FIFOReplacer : public PageReplacer {
    std::size_t next_victim = 0;
public:
    explicit FIFOReplacer(int count) : PageReplacer(count) {}
    void access_page(int page_id) override;
};
