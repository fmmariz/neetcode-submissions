public class Solution {
    public bool ValidTree(int n, int[][] edges) {
        if(edges.Count() != n - 1)
            return false;

        return DFS(n, edges);
    }

    private bool DFS(int n, int[][] edges){
        Dictionary<int,List<int>> adjacencyTree = new();

        for(int i = 0; i < edges.Count(); i++){
            adjacencyTree.TryAdd(edges[i][0], new List<int>()); 
            adjacencyTree[edges[i][0]].Add(edges[i][1]);
            adjacencyTree.TryAdd(edges[i][1], new List<int>()); 
            adjacencyTree[edges[i][1]].Add(edges[i][0]);
        }

        HashSet<int> visitedNodes = new();
        Queue<int[]> nodesToVisit = new();
        nodesToVisit.Enqueue(new int[2]{0,0});

        while(nodesToVisit.Count() > 0){
            int[] currentEdge = nodesToVisit.Dequeue();
            int originNode = currentEdge[0];
            int currentNode = currentEdge[1];
            if(visitedNodes.Contains(currentNode)) return false;
            visitedNodes.Add(currentNode);
            if(adjacencyTree.TryGetValue(currentNode, out List<int> visitableNodes)){
                foreach(int visitNode in visitableNodes){
                    if(visitNode != originNode){
                        nodesToVisit.Enqueue(new int[2]{currentNode,visitNode});
                    }
                }
            }
        }
        
        if(visitedNodes.Count() != n) return false;

        return true;
    }
}
