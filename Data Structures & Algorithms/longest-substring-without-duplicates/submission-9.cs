public class Solution {
    public int LengthOfLongestSubstring(string s) {
        Queue<char> longestSubstring = new();
        HashSet<char> existingChars = new();
        int longestLength = 0;
        int currLength = 0;
        for(int i = 0; i < s.Length; i++)
        {
                //Console.WriteLine(string.Join(",",longestSubstring));
            if(existingChars.Contains(s[i])){
                char pop = longestSubstring.Dequeue();
                existingChars.Remove(pop);
                //Console.WriteLine(string.Join(",",longestSubstring));
                while(pop != s[i]){
                    pop = longestSubstring.Dequeue();
                    existingChars.Remove(pop);
                //Console.WriteLine(string.Join(",",longestSubstring));
                }
                longestSubstring.Enqueue(s[i]);
                existingChars.Add(s[i]);
                currLength = longestSubstring.Count;
            }else{
                longestSubstring.Enqueue(s[i]);
                currLength += 1;
                existingChars.Add(s[i]);
            }
            if(longestLength < currLength) longestLength = currLength;
        }
        return longestLength;
    }
}
