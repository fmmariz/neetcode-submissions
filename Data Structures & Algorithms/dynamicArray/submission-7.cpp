#include <cstring>
#include <algorithm>
using namespace std;

class DynamicArray {
public:
    int* dynArray;
    int capacity = 0;
    int size = 0;

    DynamicArray(int capacity) {
        dynArray = new int[capacity];
        this->capacity = capacity;
        size = 0;
    }

    int get(int i) {
        return dynArray[i];
    }

    void set(int i, int n) {
        dynArray[i] = n;
    }

    void pushback(int n) {
        if(capacity == size){
            resize();
        }
        set(size, n);
        size++;
    }

    int popback() {
        size--;
        int value = dynArray[size];
        dynArray[size] = 0;
        return value;
    }

    void resize() {
        size_t doubled = capacity * 2;
        int* newArray = new int[doubled];

        copy(dynArray, dynArray + capacity, newArray);
        //memcpy(newArray, dynArray, capacity * sizeof(int));

        capacity = doubled;
        delete [] dynArray;
        dynArray = newArray;
    }

    int getSize() {
        return size;
    }

    int getCapacity() {
        return capacity;
    }
};
