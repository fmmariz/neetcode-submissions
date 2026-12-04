public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int[] returned = new int[2];
        for(int i = 0; i < nums.Length; i++)
        {
            for(int o = i+1; o < nums.Length; o++){
                if(nums[o] + nums[i] == target){
                    return new int[2]{i,o};
                }
            }
        }
        return new int[2]{-1,-1};
    }
}
