public class Solution {
    public bool CanPlaceFlowers(int[] flowerbed, int n) {
        int[] acceptable = new int[flowerbed.Length];
        
        for(int i = 0; i < flowerbed.Length; i++){
            if(flowerbed[i] == 1){
                acceptable[i] = -1;
                if(i >= 1){
                    acceptable[i-1] = -1;
                }
                if(i+1 <= flowerbed.Length-1){
                    acceptable[i+1] = -1;
                }
            }else{
                if(acceptable[i] != -1){
                    acceptable[i] = 1;
                }
            }
        }
        Console.WriteLine($"[{string.Join(",", acceptable)}]");
        int acceptableFlowers = 0;
        for(int i = 0; i < acceptable.Length; i++){
            if(acceptable[i] == 1){
                acceptableFlowers+= 1;
                acceptable[i] = 0;
                if(acceptable.Length > i+1){
                    acceptable[i+1] = 0;
                }
            }
        }
        Console.WriteLine($"{acceptableFlowers}");

        return n <= acceptableFlowers;
    }
}