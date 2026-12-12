public class Solution {

    public char[][] _board;
    public string _word;

    public bool Exist(char[][] board, string word) {
        _word = word;
        _board = board;
        _options = new int[,]{{-1,0},{0,-1},{1,0},{0,1}};
        bool result = false;
        for(int i = 0; i< board.Length; i++){
            for(int o = 0; o < board[0].Length; o++){
               if(DFS(i,o, new List<(int,int)>(), new HashSet<(int,int)>())){
                return true;
               }
            }
        }
        return false;
    }

    public int[,] _options ;

    public char GetChar(int i, int o){
        return _board[i][o];
    }

    public bool DFS(int i, int o, List<(int,int)> curWord, HashSet<(int,int)> visited){
     //   Console.WriteLine($"Attempting to visit {i},{o}...");
        if(i < 0 || o < 0 || i >= _board.Length || o >= _board[0].Length){
           // Console.WriteLine("Out of bounds!! Ejecting");
            return false;
        }
        //Console.WriteLine($"curWord.Count={curWord.Count}, word.Length={_word.Length}");
        if(visited.Contains((i,o))) return false;
        // if(curWord.Count == _word.Length) return true;
        if(GetChar(i,o) != _word[curWord.Count]) return false;

        //Console.WriteLine($"New Node!");
        visited.Add((i,o));
        curWord.Add((i,o));
        if(curWord.Count == _word.Length){
            if(GetChar(i,o) == _word[curWord.Count-1]){
                Console.WriteLine("!!!!Found result!!!!");
                return true;
            }else{
                Console.WriteLine("Not the right final word!");
                visited.Remove((i,o));
                curWord.Remove((i,o));
                return false;
            }
        }

//Console.WriteLine($"Still missing letters for the full word {curWord.Count} vs {_word.Length}");
        bool result = false;
       // Console.WriteLine($"{_word[curWord.Count-1]}");
      //  Console.WriteLine($"{GetChar(i,o)} is the {curWord.Count} letter of {_word}");
        for(int n = 0; n < _options.GetLength(0); n++){
            int newI = i+_options[n,0];
            int newO = o+_options[n,1];
            if(DFS(newI, newO, curWord, visited)){return true;}
            if(result){
                //Console.WriteLine("!!!!!!Found word!!!!!");
                return true;
            }
        }
        
        visited.Remove((i,o));
        curWord.Remove((i,o));
        return result;
    }

}
