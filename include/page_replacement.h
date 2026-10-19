#ifndef PAGE_REPLACEMENT_H
#define PAGE_REPLACEMENT_H
#include <vector>

struct PageFrame {
    int pageNumber = -1;
    bool occupied = false;
    int lastUsed = 0;
    bool referenceBit = false;
};

class Simulator {
private:
    std::vector<PageFrame> frames;
    int frameCount;
    std::vector<int> pageReferences;

public:
Simulator(const std::vector<int>& references, int count)
    : frames(count), frameCount(count), pageReferences(references) {}
    void runFIFO();
    void runLRU();
    void runOptimal();
    void runClock();
};

#endif