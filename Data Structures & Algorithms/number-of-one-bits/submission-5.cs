public class Solution {
    public int HammingWeight(uint n) {
        List<uint> checks = new ();
        uint original = 1;
        checks.Add(original);
        for(int i = 0; i < 30; i++){
            original = original << 1;
            checks.Add(original);
        }

        int onebits = 0;
        uint value = n;
        for(int i = checks.Count-1; i >= 0; i--){
            if((long) value - checks[i] >= 0){
                onebits++;
                value = value - checks[i];
                Console.WriteLine($"{value} - {checks[i]} [{i}]");
            }
        }
        return onebits;
    }
}
