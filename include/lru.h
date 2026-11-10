#pragma once

#include "page_replacement.h"

// LRU: En uzun suredir kullanilmayan sayfayi degistirir.
class LRUReplacer : public PageReplacer {
private:
    int current_time = 0;

public:
    explicit LRUReplacer(int count) : PageReplacer(count) {}

    void access_page(int page_id) override;
};
