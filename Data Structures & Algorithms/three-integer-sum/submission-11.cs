public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        List<int> sorted = new List<int>(nums);
        sorted.Sort();
        Dictionary<int[], int> dict = new();
        List<List<int>> _solutions = new();
        HashSet<(int,int,int)> _found = new();
        int left = 0, mid = 0, right = sorted.Count-1;
        //Console.WriteLine($"Finding sum...");
        while(right > 0){
            mid = right-1;
            left = 0;
            while(mid > left){
                //Console.WriteLine($"[{sorted[left]},{sorted[mid]},{sorted[right]}]");
                int sum = sorted[left] + sorted[mid] + sorted[right];
                

                if(sum > 0){
                    mid--;
                }else if(sum < 0){
                    left++;
                }else if(sum == 0 && _found.Add((sorted[left], sorted[mid], sorted[right]))){
                    //Console.WriteLine($"New solution: [{sorted[left]},{sorted[mid]},{sorted[right]}]");
                    _solutions.Add([sorted[left],sorted[mid],sorted[right]]);  
                    left++;
                }else{
                    left++;
                }
            }
            right--;
        }
       

        return _solutions;
    }
}
