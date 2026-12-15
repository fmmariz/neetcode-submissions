public class Solution {
    public int MaxProduct(int[] nums) {
        (int max, int min) memory = (nums[0],nums[0]);
        int overallMax = nums[0];
        for(int i = 1; i < nums.Length; i++){
            int num = nums[i];
            int newMax = Math.Max(Math.Max(num * memory.max, num * memory.min), num);
            int newMin = Math.Min(Math.Min(num * memory.max, num * memory.min), num);
            memory.max = Math.Max(newMax, newMin);
            memory.min = Math.Min(newMax, newMin);
            if(overallMax < memory.max) overallMax = memory.max;
        }

        return overallMax;
    }
}
