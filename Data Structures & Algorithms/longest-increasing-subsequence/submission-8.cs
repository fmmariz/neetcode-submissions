public class Solution {
    Dictionary<int, int> _bucket;
    public int LengthOfLIS(int[] nums) {
        _bucket = new();
        int max = 0;
        for(int i = 0; i < nums.Length; i++){
            int value = nums[i];
            
            if(_bucket.Count == 0) _bucket[0] = value;

            if(_bucket[0] > value) _bucket[0] = value;

            for(int o = 0; o < _bucket.Count; o++){
                int oValue = _bucket.GetValueOrDefault(o, -1001);
                int onValue = _bucket.GetValueOrDefault(o+1, -1001);

                if(value > oValue){ //IF CAN BE SEQUEL OF THE ONE CURRENTLY
                    if(onValue > value || onValue == -1001){
                        //REPLACE THE NEXT IF LOWER OR UNITIALIZED
                        _bucket[o+1] = value;
                    }
                }
            }
        }

        //Console.WriteLine($"[{string.Join(", ", _bucket.Values)}]");
        return _bucket.Count;
    }


}
