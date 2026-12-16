public class Solution {
    int[] _bestAtIndex;
    public int LengthOfLIS(int[] nums) {
        _bestAtIndex = new int[nums.Length];
        int maximal = 0;
        for(int i = nums.Length-1; i >= 0; i--){
            _bestAtIndex[i] = 1;
            for(int o = i+1; o < nums.Length; o++){
                if(_bestAtIndex[o] + 1 > _bestAtIndex[i] && nums[o] > nums[i]){
                    _bestAtIndex[i] = _bestAtIndex[o] + 1;
                }
            }
            if(_bestAtIndex[i] > maximal) maximal = _bestAtIndex[i];
        }
        //Console.WriteLine($"[{string.Join(",", _bestAtIndex)}]");
        return maximal;
    }


}
