public class Solution {
    public bool IsAnagram(string s, string t) {
        Dictionary<char, int> anagram = new();
        if(s.Length != t.Length) return false;
        for(int i = 0; i < s.Length; i++){
            if(!anagram.ContainsKey(s[i])){
                anagram[s[i]] = 0;
            }
            anagram[s[i]] += 1;
        }
        for(int i = 0; i < t.Length; i++){
            if(!anagram.ContainsKey(t[i])){
                return false;
            }
            anagram[t[i]]--;
            if(anagram[t[i]] < 0) return false;
        }
        foreach(int value in anagram.Values)
        {
            if(value != 0) return false;
        }

        return true;
    }
}
