public class Solution {
    Dictionary<int, int> bucket;
    int[] _nums;
    public int Rob(int[] nums) {
        bucket = new();
        _nums = nums;
        return Recursion(0);
    }

    public int Recursion(int i){
        if(i >= _nums.Length) return 0;
        if(bucket.TryGetValue(i, out int value)) return value;
        int skipThisOne = Recursion(i+1);
        int addThisOne = _nums[i] + Recursion(i+2);
        
        int bestThis = Math.Max(skipThisOne, addThisOne);

        bucket[i] = bestThis;

        return bestThis;
    }
}
