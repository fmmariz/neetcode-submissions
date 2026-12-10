public class Solution {
    public bool IsSubsequence(string s, string t) {
        int i = 0, o = 0;
        while(o < t.Length && i < s.Length){
            if(s[i] == t[o]){
                i++;
            }
            o++;
        }
        return i == s.Length;
    }
}