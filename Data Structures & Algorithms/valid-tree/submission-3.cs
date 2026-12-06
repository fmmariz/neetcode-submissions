public class Solution {
    public bool ValidTree(int n, int[][] edges) {
        if(edges.Length != n - 1)
            return false;

        return DFS(n, edges);
    }

    private bool DFS(int n, int[][] edges){
        Dictionary<int,List<int>> adjacencyTree = new();

        for(int i = 0; i < edges.Length; i++){
            adjacencyTree.TryAdd(edges[i][0], new List<int>()); 
            adjacencyTree[edges[i][0]].Add(edges[i][1]);
            adjacencyTree.TryAdd(edges[i][1], new List<int>()); 
            adjacencyTree[edges[i][1]].Add(edges[i][0]);
        }

        HashSet<int> visitedNodes = new();
        Queue<(int origin, int node)> nodesToVisit = new();
        nodesToVisit.Enqueue((0,0));

        while(nodesToVisit.Count > 0){
            var (originNode, currentNode) = nodesToVisit.Dequeue();
            if(visitedNodes.Contains(currentNode)) return false;
            visitedNodes.Add(currentNode);
            if(adjacencyTree.TryGetValue(currentNode, out List<int> visitableNodes)){
                foreach(int visitNode in visitableNodes){
                    if(visitNode != originNode){
                        nodesToVisit.Enqueue((currentNode,visitNode));
                    }
                }
            }
        }
        
        if(visitedNodes.Count != n) return false;

        return true;
    }
}
