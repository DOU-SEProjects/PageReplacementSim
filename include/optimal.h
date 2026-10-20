#ifndef OPTIMAL_H
#define OPTIMAL_H

#include "page_replacement.h"

#include <cstddef>
#include <iosfwd>
#include <vector>

// OPT needs the complete reference string to choose the page used farthest in
// the future. Calls to access_page must follow that string in order.
class OptimalReplacer : public PageReplacer {
public:
    OptimalReplacer(const std::vector<int>& references, int frameCount,
                    std::ostream& output);

    void access_page(int page_id) override;
    void run();

private:
    const std::vector<int> references_;
    std::size_t next_reference_;
    std::ostream& output_;

    std::size_t choose_victim() const;
    void print_step(int page_id, bool hit) const;
};

void runOptimal(const std::vector<int>& references, int frameCount,
                std::ostream& output);

#endif // OPTIMAL_H
