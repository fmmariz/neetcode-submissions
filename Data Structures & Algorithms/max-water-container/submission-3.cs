public class Solution {
    public int MaxArea(int[] heights) {
        int i = 0 , o = heights.Length - 1;
        int biggestVolume = -1;
        while(o > i){
            int curVolume = (o-i) * Math.Min(heights[i], heights[o]);
            if(curVolume > biggestVolume) biggestVolume = curVolume;
            if(heights[o] > heights[i]){
                i++;
            }else{
                o--;
            }
        }
        return biggestVolume;
    }
}
