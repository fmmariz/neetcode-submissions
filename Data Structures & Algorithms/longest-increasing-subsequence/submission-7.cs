public class Solution {
    int[] _nums;
    Dictionary<(int,int),int> _memoi;
    public int LengthOfLIS(int[] nums) {
        _memoi = new();
        _nums = nums;
        return DFS(-1001, 0);
    }

    public int DFS(int parentValue, int position){

        if(position >= _nums.Length){
            return 0;
        }

        if(_memoi.TryGetValue((parentValue, position), out int value)){
            return value;
        }

        int currentValue = _nums[position];

        int include = 0;
        int exclude = 0;

        if(parentValue < currentValue){
            if(_memoi.TryGetValue((currentValue, position+1), out int value2)){
                include = 1 + value2;
            }else{
                int dfs = DFS(currentValue, position+1);
                include = 1 + dfs;
                _memoi[(currentValue, position+1)] = dfs;
            }
        }

        if(_memoi.TryGetValue((parentValue, position+1), out int value3)){
            exclude = value3;
        }else{
            exclude = DFS(parentValue, position+1);
            _memoi[(parentValue, position+1)] = exclude;
        }

        int maxCurrent = Math.Max(exclude, include);

        //_memoi[(parentValue, position)] = maxCurrent;

        return maxCurrent;
    }

}
