public class Solution {
    public uint ReverseBits(uint n) {
        uint rev = 0;
        for(int i = 0; i < 32; i++){
            uint bitA = (n >> i) & 1;
            rev = (bitA << 31-i) | rev;
        }
        //Console.WriteLine(Convert.ToString(n, 2));
        //Console.WriteLine(Convert.ToString(rev,2));
        return rev;
    }
}
