public class Solution {
    private Dictionary<int, int> waysToClimb = new();

    public int ClimbStairs(int n) {
        waysToClimb[0] = 0;
        waysToClimb[1] = 1;
        waysToClimb[2] = 2;
        return GetWaysToClimb(n);
    }

    private int GetWaysToClimb(int n){
        if(n < 0){
            return 0;
        }
        if(waysToClimb.TryGetValue(n, out int value)){
            return value;
        }else{
            waysToClimb[n] = GetWaysToClimb(n-1) + GetWaysToClimb(n-2);
            return waysToClimb[n];
        }
    }
}
