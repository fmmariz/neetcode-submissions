public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> counter = new();
        foreach(int num in nums){
            counter[num] = counter.GetValueOrDefault(num) + 1;
        }

        List<int>[] counting = new List<int>[nums.Length + 1];
        foreach(int i in counter.Keys){
            int value = counter[i];
            (counting[value] ??= new()).Add(i);
        }

        int[] result = new int[k];
        int found = 0;
        for(int i = counting.Length-1; i > 0 && found < k; i--){
            if(counting[i] == null) continue;
            foreach(int num in counting[i]){
                result[found++] = num;
                if(found == k) break;
            }
        }
        return result;
    }
}
