public class Solution {
    public int SubsetXORSum(int[] nums) {
        int sum = DFS(0, 0, nums);
        return sum;
    }

    public int DFS(int i, int currentXOR, int[] nums){
        if(i == nums.Length){
            return currentXOR;
        }
        int with = DFS(i+1, nums[i] ^ currentXOR, nums);
        //Console.WriteLine($"With {nums[i]} == {with}");
        int without = DFS(i+1, currentXOR, nums);
        //Console.WriteLine($"Without {nums[i]} == {without}");

        return with + without;
    }
}