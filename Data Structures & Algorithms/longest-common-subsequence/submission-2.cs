public class Solution {
    string _text1;
    string _text2;
    Dictionary<(int,int),int>  _dp; 
    public int LongestCommonSubsequence(string text1, string text2) {
        _dp = new();
        _text1 = text1;
        _text2 = text2;
        return DFS(0,0);
    }

    public int DFS(int i, int o){
        if(_dp.TryGetValue((i,o), out int savedResult)) return savedResult;
        if(i >= _text1.Length || o >= _text2.Length) return 0;
        if(_text1[i] == _text2[o]){ 
            int result = 1+DFS(i+1, o+1);
            _dp[(i,o)] = result;
            return 1+DFS(i+1, o+1);
        }else{
            int nextI = DFS(i+1, o);
            int nextO = DFS(i, o+1);
            int result = Math.Max(nextI,nextO);
            _dp[(i,o)] = result;
            return result;
        }
    }
}
