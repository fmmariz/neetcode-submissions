public class Solution {
    public int FindMin(int[] nums) {
        Queue<int> _pointer = new();
        _pointer.Enqueue(0);
        int minimum = int.MinValue;
        while(_pointer.TryDequeue(out int node)){
            if(node >= nums.Length) continue;
            if(minimum == int.MinValue){ minimum = nums[node]; }
            if(minimum > nums[node]){ return nums[node]; }
            _pointer.Enqueue(NodeLeft(node));
            _pointer.Enqueue(NodeRight(node));
        }
        return minimum;
    }

    public int NodeLeft(int i){
        return 2*i+1;
    }

    public int NodeRight(int i){
        return 2*i+2;
    }
}
