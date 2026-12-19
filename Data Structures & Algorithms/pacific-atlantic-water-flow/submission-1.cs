public class Solution {

    (int,int)[] acceptableMoves = new (int,int)[]{
        (0,1),
        (1,0),
        (0,-1),
        (-1,0)
    };

    int[][] _heights;
    HashSet<(int,int)> _reachesPacific;
    HashSet<(int,int)> _reachesAtlantic;

    public List<List<int>> PacificAtlantic(int[][] heights) {
        _heights = heights;

        _reachesPacific = new();
        _reachesAtlantic = new();

        List<List<int>> results = new();

        for(int x = 0; x < heights[0].Length; x++){
            ReachesSeaPacificDFS(x,0);
            ReachesSeaAtlanticDFS(x,heights.Length-1);
            //Console.WriteLine($"Starting atlantic at {x},{heights.Length-1}");
        }
        for(int y = 0; y < heights.Length; y++){
            ReachesSeaPacificDFS(0,y);
            ReachesSeaAtlanticDFS(heights[0].Length-1,y);
            //Console.WriteLine($"Starting atlantic at {heights[0].Length-1},{y}");
        }

        HashSet<(int,int)> both = new HashSet<(int,int)>(_reachesAtlantic);
        both.IntersectWith(_reachesPacific);

        //.WriteLine($"Pacific =>  [{string.Join(",",_reachesPacific)}]");
        //Console.WriteLine($"Atlantic => [{string.Join(",",_reachesAtlantic)}]");
        //Console.WriteLine($"Both =>     [{string.Join(",",both)}]");

        foreach((int,int) a in both){
            (int y, int x) k = a;
            results.Add(new List<int>(){k.x,k.y});
        }

        return results;
    }

    //LEFT pacific RIGHT atlantic
    public void ReachesSeaPacificDFS(int x, int y){
        //Console.WriteLine($"Pacific visiting {x},{y}");
        _reachesPacific.Add((x,y));
        foreach((int,int) move in acceptableMoves){
            (int addX, int addY) = move;
            if(x+addX >= 0 && x+addX < _heights[0].Length && y+addY >= 0 && y+addY < _heights.Length){
                //Console.WriteLine($"Visiting {x},{y}");
                if(_heights[y][x] <= _heights[y+addY][x+addX] && !_reachesPacific.Contains((x+addX,y+addY))){
                    ReachesSeaPacificDFS(x+addX,y+addY);
                }
            }
        }
    }

    public void ReachesSeaAtlanticDFS(int x, int y){
        //Console.WriteLine($"Atlantic visiting {x},{y}");
        _reachesAtlantic.Add((x,y));
        foreach((int,int) move in acceptableMoves){
            (int addX, int addY) = move;
            if(x+addX >= 0 && x+addX < _heights[0].Length && y+addY >= 0 && y+addY < _heights.Length){
                //Console.WriteLine($"Visiting {x},{y}");
                if(_heights[y][x] <= _heights[y+addY][x+addX] && !_reachesAtlantic.Contains((x+addX,y+addY))){
                    ReachesSeaAtlanticDFS(x+addX,y+addY);
                }
            }
        }
    }
}
