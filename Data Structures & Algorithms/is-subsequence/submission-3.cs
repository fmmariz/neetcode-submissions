public class Solution {
    public bool IsSubsequence(string s, string t) {
        Queue<char> substring = new Queue<char>(s);
        Queue<char> mainString = new Queue<char>(t);

        if(mainString.Count == 0) return false;
        if(substring.Count == 0) return true;
        while(substring.TryDequeue(out char a)){
            while(mainString.TryDequeue(out char b)){
                if(a==b) break;
            }
            if(mainString.Count == 0 && substring.Count != 0) return false;
        }
        return true;
    }
}