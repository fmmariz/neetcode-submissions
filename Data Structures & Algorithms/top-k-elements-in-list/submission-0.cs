public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        HashSet<int> uniques = new HashSet<int>(nums);
        Dictionary<int, int> counter = new();
        PriorityQueue<int,int> sorted = new();
        foreach(int i in nums){
            if(!counter.TryAdd(i,-1)){
                counter[i] -= 1;
            }
        }
        
        foreach(int i in counter.Keys){
            sorted.Enqueue(i, counter[i]);
        }

        int[] returnedList = new int[k];
        for(int i = 0; i < k; i++){
            returnedList[i] = sorted.Dequeue();
        }

        return returnedList;
    }
}
