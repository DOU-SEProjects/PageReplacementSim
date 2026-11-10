#ifndef OPTIMAL_H
#define OPTIMAL_H

#include "page_replacement.h"

#include <cstddef>
#include <vector>

// OPT needs the complete reference string to choose the page used farthest in
// the future. Calls to access_page must follow that string in order.
class OptimalReplacer : public PageReplacer {
public:
    OptimalReplacer(const std::vector<int>& references, int frameCount);

    void access_page(int page_id) override;

private:
    const std::vector<int> references_;
    std::size_t next_reference_ = 0;

    std::size_t choose_victim() const;
};

#endif // OPTIMAL_H
