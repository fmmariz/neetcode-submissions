public class Solution {
    Dictionary<int, int> coinMemoization = new();
    public int CoinChange(int[] coins, int amount) {
        SortedSet<int> coinSet = new SortedSet<int>(coins);
        int result = DFS(coinSet, amount);
        if(result >= 10000) return -1;
        return result;
    }

    public int DFS(SortedSet<int> coinSet, int amount){
        if(amount == 0) return 0;
        if(coinMemoization.TryGetValue(amount, out int requiredCoins)){
        //    Console.WriteLine($"{amount} already checked: {requiredCoins}");
            return requiredCoins;
        }
        int lowest = 10000;
        var currentCoinSet = new SortedSet<int>(coinSet);
        int max = currentCoinSet.Max;
        while(max > amount){
            currentCoinSet.Remove(max);
            max = currentCoinSet.Max;
        }

        foreach(int coin in currentCoinSet){
            //Console.WriteLine($"Going down {amount} with a {coin} reduction ( -> {amount - coin})");
            int coinsRequired = 1 + DFS(currentCoinSet, amount - coin);
            if((lowest > coinsRequired)){
                lowest = coinsRequired;
            }
        }
        
        coinMemoization[amount] = lowest;
       // Console.WriteLine($"{amount} saved with {lowest}");
        return lowest;

    }
}
