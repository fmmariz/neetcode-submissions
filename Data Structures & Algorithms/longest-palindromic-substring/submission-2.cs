public class Solution {
    public string LongestPalindrome(string s) {
        //List<string> debugDisableMe = new();
        string longestSubstring = "";
        
        //Move the pointer of the center of the substring
        for(int i = 0; i < s.Length; i++){
            //Verify both sides, for a palindrome with odd size and a center
            //Console.WriteLine($"[{i}]");
            for(int k = 0; i+k < s.Length && i-k>=0; k++){
                //Console.WriteLine($"Attempting odd: {s.Substring(i-k, (i+k+1) - (i-k))}");
                //Console.WriteLine($"{s[i+k]} == {s[i-k]}?");
                if(s[i+k] == s[i-k] && (i+k) - (i-k) >= longestSubstring.Length){
                    longestSubstring = s.Substring(i-k, (i+k+1) - (i-k));
                    //debugDisableMe.Add(s.Substring(i-k, (i+k+1) - (i-k)));
                }else if(s[i+k] != s[i-k]){
                    //No palindrome has unmatching characters within it
                    //Console.WriteLine("DIFFERENT");
                    break;
                }
            }
        }

        for(int i = 0; i < s.Length; i++){
            //Verify both sides, for a palindrome with an even size and no center
            for(int k = 1; i+k < s.Length && i+1-k >= 0; k++){
               // Console.WriteLine($"Attempting even: {s.Substring((i+1)-k, (i+k+1) - ((i+1)-k))}");
               // Console.WriteLine($"{s[i+k]} == {s[i+1-k]}?");
                if(s[i+k] == s[i+1-k] && (i+k)-(i+1-k) >= longestSubstring.Length){
                    longestSubstring = s.Substring(i+1-k, (i+k+1) - (i+1-k));
                    //debugDisableMe.Add(s.Substring(i+1-k, (i+k+1) - (i+1-k)));
                }else if(s[i+k] != s[i+1-k]){
                    //Console.WriteLine("DIFFERENT");
                    //No palindrome has unmatching characters within it
                    break;
                }
            }
        }

        //Console.WriteLine($"All Palindromes List: [{string.Join(", ", debugDisableMe)}]");

        return longestSubstring;
    }
}
