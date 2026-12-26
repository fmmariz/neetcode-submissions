public class Solution {
    int[] array;

    public int UniquePaths(int m, int n) {
        array = new int[m];

        Array.Fill(array, 1);

        for(int i = n-2; i >= 0; i--){
            for(int o = m-2; o >= 0; o--){
                array[o] = array[o] + array[o+1];
            }
        }

        return array[0];
    }



}
