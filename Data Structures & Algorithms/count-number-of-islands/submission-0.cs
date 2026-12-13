public class Solution {
    HashSet<(int,int)> _visitedNodes;
    char[][] _grid;

    public int NumIslands(char[][] grid) {
        _visitedNodes = new();
        _grid = grid;
        int islands = 0;

        for(int y = 0; y < grid.Length; y++){
            for(int x = 0; x < grid[0].Length; x++){

                if(_visitedNodes.Contains((y,x))){ continue; }

                if(grid[y][x] == '1'){
                    islands++;
                }
                    
                BFS(grid[y][x],y,x);
            }
        }

        return islands;
    }

    public List<(int,int)> _movements = new(){
        (-1,0),
        (0,-1),
        (1,0),
        (0,1)
    };

    public void BFS(char celltype, int initialy, int initialx){
        if(initialy >= _grid.Length 
        || initialx >= _grid[0].Length
        || initialx < 0
        || initialy < 0){ return; }

        if(_grid[initialy][initialx] != celltype){ return;}

        if(_visitedNodes.Add((initialy,initialx))){
            //Console.WriteLine($"Visiting {initialx},{initialy}");
            foreach((int,int) movement in _movements){
                var (x,y) = movement;
                BFS(celltype, initialy + y, initialx + x);
            }
        }
    }
}
