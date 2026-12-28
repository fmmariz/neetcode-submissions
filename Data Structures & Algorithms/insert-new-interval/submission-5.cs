public class Solution {
    public int[][] Insert(int[][] intervals, int[] newInterval) {
        bool[][] filled = new bool[100001][];
        foreach(int[] interval in intervals){
            for(int i = interval[0]; i<=interval[1]; i++){
                if(filled[i]== null) filled[i] = new bool[2];
                filled[i][0] = true;
                if(i!=interval[1]) filled[i][1] = true;
                //Console.WriteLine($"{i} {filled[i][0]},{filled[i][1]}");
            }
        }

        for(int i = newInterval[0]; i<= newInterval[1]; i++){
            if(filled[i] == null) filled[i] = new bool[2];
            filled[i][0] = true;
            if(i!=newInterval[1]) filled[i][1] = true;
        }

        List<int[]> retintervals = new();
        int start = -1;
        for(int i = 0; i < 100001; i++){
            if(filled[i] == null) continue;
            if(start == -1 && filled[i][0] == true){
                start = i;
                if(filled[i][1] == false){
                    retintervals.Add(new int[]{start,start});
                    start = -1;
                }
            }else if(start != -1 && filled[i][1] == false){
                retintervals.Add(new int[]{start, i});
                start = -1;
            }
        }

        return retintervals.ToArray();
    }
}
