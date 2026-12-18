public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> set = new HashSet<int>(nums);
        int totalLongest = 0;
        foreach(int i in set){
            if(set.Contains(i-1)) continue;
            int pointer = i+1;
            int longest = 1;
            while(set.Contains(pointer)){
                pointer++;
                longest++;
            }
            totalLongest = Math.Max(longest,totalLongest);
        }
        return totalLongest;
    }
}
