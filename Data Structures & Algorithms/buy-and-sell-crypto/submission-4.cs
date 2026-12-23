public class Solution {
    public int MaxProfit(int[] prices) {
        int maxProfit = 0;
        for(int i = 0; i < prices.Length; i++)
        {
        int curValue = prices[i];
        if(i > 0){
        prices[i] = Math.Min(prices[i-1], curValue);
        }else{
        prices[i] = curValue;
        }
        maxProfit = Math.Max(curValue-prices[i], maxProfit);

        }
        return maxProfit;
    }
}
