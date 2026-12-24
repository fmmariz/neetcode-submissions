public class Solution {
    public bool IsPalindrome(string s){
        string lower = s.ToLower();
        int left = 0, right = lower.Length-1;
        while(left < right){
        char leftC = lower[left], rightC = lower[right];
        if(!IsAlphanumeric(leftC)){
        left++;
        continue;
        }
        if(!IsAlphanumeric(rightC)){
        right--;
        continue;
        }
        //Console.WriteLine($"{leftC} == {rightC }?");
        if(leftC != rightC) return false;
        left++;
        right--;
        }
        return true;
}

    public bool IsAlphanumeric(char a){
        int cv = a-0;
        int ca = 'a'-0;
        int cz = 'z'-0;
        int cA = 'A'-0;
        int cZ = 'Z'-0;
        int c0 = '0'-0;
        int c9 = '9'-0;
        if((cv >= ca && cv <= cz) || (cv >= cA && cv <= cZ) || (cv >= c0 && cv <= c9)
        ){
        return true;
        }
        return false;
        }
}
