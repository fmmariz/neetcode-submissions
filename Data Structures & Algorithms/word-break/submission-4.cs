public class Solution {
    List<string> _wordDict;
    HashSet<string> _visited;
    public bool WordBreak(string s, List<string> wordDict) {
        _wordDict = wordDict;
        _visited = new();
        return BFS(s);
    }

    public bool BFS(string s){
        Queue<string> visitedOptions = new();
        visitedOptions.Enqueue(s);
        while(visitedOptions.TryDequeue(out string curState)){
            //Console.WriteLine($"Visiting {curState}...");
            //_visited.Add(curState)
            foreach(string substring in _wordDict){
                if(substring.Length > curState.Length) continue; 
                if(substring == curState) return true;
                //Console.WriteLine($"{curState.Substring(0, substring.Length)} == {substring}");
                if(curState.Substring(0, substring.Length) == substring){
                    //Console.WriteLine($"{curState}");
                    string newString = curState.Substring(substring.Length, curState.Length - substring.Length);
                    if(_visited.Add(newString)){
                        visitedOptions.Enqueue(newString);  
                    }
                }
            }
        }
        return false;
    }
}
