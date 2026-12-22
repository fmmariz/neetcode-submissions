public class Solution {
    public int CountSubstrings(string s) {
        int solutions = 0;

        for(int i = 0; i < s.Length; i++){
            int distance = 0;
            for(int o = 0; i-o >= 0 && o+i < s.Length; o++){
                if(s[i-o] == s[i+o]){
                    solutions++;
                }else{
                    break;
                }   
            }

            for(int o = 0; i-o >= 0 && 1+o+i < s.Length; o++){
                if(s[i-o] == s[i+1+o]){
                    solutions++;
                }else{
                    break;
                }
            }
        }
        
        return solutions;   
    }
}
