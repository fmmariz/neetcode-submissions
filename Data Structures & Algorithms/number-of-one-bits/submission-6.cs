public class Solution {
    public int HammingWeight(uint n) {
        int bits = 0;

        while(n != 0){
            n &= n - 1;
            bits++;
        }
        
        return bits;
    }
}
