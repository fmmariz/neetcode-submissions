public class Solution {
    public int LengthOfLIS(int[] nums) {
        List<int> buckets = new();

        foreach(int value in nums){
            //Binary Search
            int min = 0;
            int max = buckets.Count - 1;
            int target = buckets.Count;

            while(min <= max){
                int mid = (min+max)/2;

                if(buckets[mid] >= value){
                    target = mid;
                    max = mid - 1;
                }else{
                    min = mid + 1;
                }
            }

            if(target == buckets.Count) buckets.Add(value);
            else buckets[target] = value;
        }

        return buckets.Count;
    }
}
