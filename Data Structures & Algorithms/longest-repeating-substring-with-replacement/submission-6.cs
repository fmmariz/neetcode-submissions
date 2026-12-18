public class Solution {
    public int CharacterReplacement(string s, int k) {
        int left = 0;
        int longestCurr = -1;
        int longestTotal = -1;
        int[] map = new int[26];

        for(int right = 0; right < s.Length; right++){
            map[s[right] - 'A']++;

            longestCurr = Math.Max(longestCurr, map[s[right] - 'A']);

            while((right - left +1) - longestCurr > k){
                map[s[left]-'A']--;
                left++;
            }

            longestTotal = Math.Max(
                longestTotal,
                right - left+1
            );
            
        }

        return longestTotal;
    }
}
