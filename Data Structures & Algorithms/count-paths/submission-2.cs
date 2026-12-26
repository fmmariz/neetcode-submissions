public class Solution {
    int[,] map;

    public int UniquePaths(int m, int n) {
        map = new int[m,n];

        for(int i = n-1; i >= 0; i--){
            for(int o = m-1; o >= 0; o--){
                //Console.WriteLine($"Attempting x={o},y={i}");
                int total = 0;
                if(o == m-1 && i == n - 1){
                    total = 1;
                }else if(o == m-1)
                {
                    total = map[o,i+1];
                }else if(i == n-1){
                    total = map[o+1,i];
                }else{
                    total = map[o+1,i] + map[o,i+1];
                }
                map[o,i] = total;
                //Console.WriteLine($"Value found = {total}");
            }
        }

        return map[0,0];
    }



}
