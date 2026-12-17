public class Solution {
    public int MaxSubArray(int[] nums) {
        int bestCur = int.MinValue;
        int bestPrev = int.MinValue+10001;
        for(int i = 0; i < nums.Length; i++){
            bestPrev = Math.Max(bestPrev+nums[i], nums[i]);
            bestCur = Math.Max(bestCur, bestPrev);
        }
        return bestCur;
    }
}
