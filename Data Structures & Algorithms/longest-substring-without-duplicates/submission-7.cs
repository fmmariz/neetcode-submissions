public class Solution {
    public int LengthOfLongestSubstring(string s) {
        Queue<char> longestSubstring = new();
        int longestLength = 0;
        int currLength = 0;
        for(int i = 0; i < s.Length; i++)
        {
                //Console.WriteLine(string.Join(",",longestSubstring));
            if(longestSubstring.Contains(s[i])){
                char pop = longestSubstring.Dequeue();
                //Console.WriteLine(string.Join(",",longestSubstring));
                while(pop != s[i]){
                    pop = longestSubstring.Dequeue();
                //Console.WriteLine(string.Join(",",longestSubstring));
                }
                //longestSubstring = new();
                longestSubstring.Enqueue(s[i]);
                currLength = longestSubstring.Count;
            }else{
                longestSubstring.Enqueue(s[i]);
                currLength += 1;
            }
            if(longestLength < currLength) longestLength = currLength;
        }
        return longestLength;
    }
}
