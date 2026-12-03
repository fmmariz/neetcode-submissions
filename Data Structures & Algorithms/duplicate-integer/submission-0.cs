public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> set = new();

        set.UnionWith(nums);
        return set.Count() != nums.Length;
    }
}