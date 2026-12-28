public class Solution {
    public int[][] Insert(int[][] intervals, int[] newInterval) {
        //Dealing with empty lists
        if(intervals.Length == 0) {
            return new int[][]{newInterval};
        }

        //BINARY SEARCH

        int n = intervals.Length;
        int target = newInterval[0];
        int left = 0, right = n - 1; // binary search pointers

        //FIND POSITION
        while (left <= right){
            int mid = left+(right-left)/2; //Think this is safer.
            if(intervals[mid][0] < target){ //aiming for the first before it.
                left = mid + 1;
            }else{
                right = mid - 1;
            }
        }

        //building returning array with it on the exact right position
        List<int[]> result = new List<int[]>();
        for(int i = 0; i < left; i++){
            result.Add(intervals[i]);
        }

        result.Add(newInterval);

        for(int i = left; i < n; i++){
            result.Add(intervals[i]);
        }

        //Merging
        List<int[]> merged = new List<int[]>();
        foreach(int[] interval in result){
            if(merged.Count == 0 ||
            merged[merged.Count-1][1]<interval[0]){
                merged.Add(interval);
            }else{
                merged[merged.Count - 1][1] = Math.Max(merged[merged.Count-1][1], interval[1]);
            }
        }
        return merged.ToArray();;
    }
}
