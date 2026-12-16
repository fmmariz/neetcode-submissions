public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> anagrams = new();

        foreach(string s in strs){
            int[] key = new int[26];
            foreach(char a in s){
                //Console.WriteLine("Creating key...");
                key[a - 'a']++;
            }
            //Console.WriteLine("Adding to anagram...");
            if(!anagrams.ContainsKey(string.Join(",", key))){
                //Console.WriteLine($"New key: [{string.Join(",", key)}]");
                anagrams[string.Join(",", key)] = new List<string>();
            }
            anagrams[string.Join(",", key)].Add(s);
        }

        return anagrams.Values.ToList();
    }
}
