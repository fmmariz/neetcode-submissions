public class Solution {
    
    public int CoinChange(int[] coins, int amount) {
        HashSet<int> visitedAmount = new HashSet<int>();
        Queue<(int, int)> amountToExplore = new Queue<(int,int)>();
        amountToExplore.Enqueue((0, amount));
        while(amountToExplore.TryDequeue(out var pair)){
            var (coinsUsed, remainingAmount) = pair;
            if(visitedAmount.Add(remainingAmount)){
                if(remainingAmount == 0) return 0;
                foreach(int coin in coins){
                    if(remainingAmount - coin == 0) return coinsUsed+1;
                    if(coin < remainingAmount){
                        amountToExplore.Enqueue((coinsUsed + 1, remainingAmount - coin));

                    }
                }
            }
        }
        return -1;
    }
}
