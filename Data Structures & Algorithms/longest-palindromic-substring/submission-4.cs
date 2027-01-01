public class Solution {
    public string LongestPalindrome(string s) {
        string newFormat = $"#{string.Join('#',s.ToCharArray())}#";
        int[] radius = new int[newFormat.Length];
        string returned = "";
        int center = 0,  curRadi = 0;
        while(center < newFormat.Length){
            while(center-curRadi -1 >= 0 && center+curRadi +1 < newFormat.Length
            && newFormat[center-curRadi-1] == newFormat[center+curRadi+1]){
               curRadi++;
            }
            radius[center] = curRadi;

            string substring = newFormat.Substring(center-radius[center], 2*radius[center]+1);
            if(substring.Length > returned.Length) returned = substring;
            //Console.WriteLine($"Reached edge of string, moving center.");
            
            int right = center + radius[center];
            int newCenter = center + 1;
            int nextRadi = 0;

            while (newCenter <= right){
                int mirrored = radius[ 2 * center - newCenter];
                int limit = right - newCenter;
                if (mirrored == limit){
                    nextRadi = limit;
                    break;
                }
                radius[newCenter] = Math.Min(mirrored, limit);
                newCenter++;
            }

            center = newCenter;
            curRadi = nextRadi;
        }

        //Console.WriteLine($"Radii = [{string.Join(",",radius)}]");
        return returned.Replace("#","");
    }
}
