public class Solution {
    Dictionary<int, int> coinMemoization = new();
    SortedSet<int> coinSet; 

    public int CoinChange(int[] coins, int amount) {
        coinSet = new SortedSet<int>(coins);
        int result = DFS(amount);
        if(result >= 10000) return -1;
        return result;
    }

    public int DFS(int amount){
        if(amount == 0) return 0;
        if(coinMemoization.TryGetValue(amount, out int requiredCoins)){
        //    Console.WriteLine($"{amount} already checked: {requiredCoins}");
            return requiredCoins;
        }

        int lowest = 10000;
        foreach(int coin in coinSet){
            if(coin > amount) continue;
            //Console.WriteLine($"Going down {amount} with a {coin} reduction ( -> {amount - coin})");
            int coinsRequired = 1 + DFS(amount - coin);
            if((lowest > coinsRequired)){
                lowest = coinsRequired;
            }
        }
        
        coinMemoization[amount] = lowest;
       // Console.WriteLine($"{amount} saved with {lowest}");
        return lowest;

    }
}
