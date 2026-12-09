public class Solution {
    public bool CanPlaceFlowers(int[] flowerbed, int n) {
        int placeableFlowers = 0;
        for(int i = 0; i < flowerbed.Length; i++){
            bool placeable = true;
            if(i > 0) placeable &= (flowerbed[i-1] == 0);
            placeable &= (flowerbed[i] == 0);
            if(i < flowerbed.Length - 1) placeable &= (flowerbed[i+1] == 0);
            if(placeable){
                flowerbed[i] = 1;
                placeableFlowers++;
                if(placeableFlowers >= n) return true;
            }
        }
        return placeableFlowers >= n;
    }
}