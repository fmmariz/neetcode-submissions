public class Solution {
    public int MaxProfit(int[] prices) {
        int[] lowestExis = new int[prices.Length];
        int maxProfit = 0;
        for(int i = 0; i < prices.Length; i++)
        {
        int curValue = prices[i];
        if(i > 0){
        lowestExis[i] = Math.Min(lowestExis[i-1], curValue);
        }else{
        lowestExis[i] = curValue;
        }
        maxProfit = Math.Max(curValue-lowestExis[i], maxProfit);

        }
        return maxProfit;
    }
}
