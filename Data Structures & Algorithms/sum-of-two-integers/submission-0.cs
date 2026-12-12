public class Solution {
    public int GetSum(int a, int b) {
        int sum = 0;
        int carryover = 0;
        for(int i = 0; i < 32; i++){
            int bitA = (a >> i) & 1;
            int bitB = (b >> i) & 1;

            var result = bitA ^ bitB;
            result = result ^ carryover;
            carryover = (bitA & bitB) | (bitA & carryover) | (bitB & carryover);
            //Console.WriteLine($"Bit at {i}: {result}");
            sum = (result << i) | sum;
            //Console.WriteLine(Bin(sum));
        }
        return sum;
    }

    public string Bin(int i){
        return Convert.ToString(i, 2);
    }
}
