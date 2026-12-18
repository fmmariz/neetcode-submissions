public class Solution {
    public int CharacterReplacement(string s, int k) {
        int left = 0, right = 0;
        int longestCurr = -1;
        int longestChar = -1;
        int longestTotal = -1;
        int[] map = new int[26];

        while(left <= right){
            int length = right - left;

            if(length > longestCurr + k && longestCurr != -1){
                //Console.WriteLine($"Broken acceptable limit, {length} > {longestCurr+k}");
                
                map[s[left]-'A']--;
                //Console.WriteLine($"Moving left pointer, removing 1 {s[left]}");
                left++;
            }else{
                longestTotal = Math.Max(longestTotal, length);

                if(right >= s.Length) break;
                

                //Console.WriteLine($"{s[right]}+1");
                map[s[right]-'A']++;

                //Console.WriteLine($"[{string.Join(",",s.Substring(left,(right+1)-left))}]");

                if(map[s[right]-'A'] > longestCurr){
                    longestCurr = map[s[right]-'A'];
                    longestChar = s[right]-'A'; 
                }

                //Console.WriteLine($"Totals: [{string.Join(",",map)}]");
                
                right++;
            }
        }
        return longestTotal;
    }
}
