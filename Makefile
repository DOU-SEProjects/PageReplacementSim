CXX = g++
CXXFLAGS = -std=c++17 -Wall -Wextra -Iinclude
TARGET = simulator
SRCS = src/main.cpp src/input_parser.cpp src/fifo.cpp src/simulator.cpp src/optimal.cpp src/clock.cpp
OBJS = $(SRCS:.cpp=.o)
DEPS = $(OBJS:.o=.d)
all: $(TARGET)
$(TARGET): $(OBJS)
	$(CXX) $(CXXFLAGS) -o $(TARGET) $(OBJS)
%.o: %.cpp
	$(CXX) $(CXXFLAGS) -MMD -MP -c $< -o $@
-include $(DEPS)
clean:
	rm -f $(OBJS) $(DEPS) $(TARGET) $(TARGET).exe build/interface_tests.exe build/simulator_tests.exe build/optimal_tests.exe build/clock_tests.exe build/comparison_tests.exe
test: all
	mkdir -p build
	$(CXX) $(CXXFLAGS) tests/interface_test.cpp -o build/interface_tests.exe
	./build/interface_tests.exe
	$(CXX) $(CXXFLAGS) tests/simulator_test.cpp src/fifo.cpp src/simulator.cpp src/input_parser.cpp -o build/simulator_tests.exe
	./build/simulator_tests.exe
	$(CXX) $(CXXFLAGS) tests/optimal_test.cpp src/optimal.cpp src/simulator.cpp src/input_parser.cpp -o build/optimal_tests.exe
	./build/optimal_tests.exe
	$(CXX) $(CXXFLAGS) tests/clock_test.cpp src/clock.cpp src/simulator.cpp -o build/clock_tests.exe
	./build/clock_tests.exe
	$(CXX) $(CXXFLAGS) tests/comparison_test.cpp src/fifo.cpp src/optimal.cpp src/clock.cpp src/simulator.cpp -o build/comparison_tests.exe
	./build/comparison_tests.exe
.PHONY: all clean test
