public class Solution {
    int[] _dp;

    //Bottom-up example
    public int Rob(int[] nums) {
        //Handle edge cases at the start
        if(nums.Length == 0) return 0;
        if(nums.Length == 1) return nums[0];

        //Create the initial states since you can't infer it with the algorithm
        _dp = new int[nums.Length];
        _dp[0] = nums[0];
        _dp[1] = Math.Max(nums[0], nums[1]);

        //Dynamic Programming saves the following: Either forego the current cell and just stick with the previous cell value, or ignore the previous cell and add the current one on top and save it.
        for(int i = 2; i < nums.Length; i++){
            _dp[i] = Math.Max(_dp[i-1], nums[i] + _dp[i-2]);
        }

        return _dp[nums.Length-1];
    }

}
