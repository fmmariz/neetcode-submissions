public class Solution {
    public Dictionary<int, int> ShortestPath(int n, List<List<int>> edges, int src) {
        //Initialize with "infinite" distance
        Dictionary<int,int> distanceList = new();
        for(int i = 0; i < n; i++){
            distanceList[i] = -1;
        }

        //Initialize an adjacency list
        List<List<List<int>>> adjacencyList = new();
        for(int i = 0; i < n; i++){
            adjacencyList.Add(new List<List<int>>());
        }
        foreach(List<int> edge in edges){
            adjacencyList[edge[0]].Add(edge);
        }

        //The initial node is always the one with 0 distance to get to
        distanceList[src] = 0;

        //Visit Order
        HashSet<int> visitedNodes = new();
        PriorityQueue<int, int> visitOrder = new();
        visitOrder.Enqueue(src,0);

        //Start going down the graph, for each node that exists
        while(visitOrder.Count > 0){
            //Pop the lowest distance available node
            bool canProceed = false;
            int currentNode = -1;
            while(!canProceed){
                if(!visitOrder.TryDequeue(out currentNode, out int nodeDistance)){
                    break;
                }
                if(distanceList[currentNode] >= nodeDistance || distanceList[currentNode] < 0){
                    Console.WriteLine($"{distanceList[currentNode]} <= {nodeDistance}");
                    canProceed = true;
                }
            }
            Console.WriteLine($"{currentNode}");
            for(int j = 0; j < adjacencyList[currentNode].Count(); j++){
                    //Set the distance to all neighbor paths to be self+the distance to them if they are lower than the current min distance
                    int targetNode = adjacencyList[currentNode][j][1];
                    int newValue = distanceList[currentNode] + adjacencyList[currentNode][j][2];
                    if(newValue < distanceList[targetNode] || distanceList[targetNode] < 0){
                        distanceList[targetNode] = newValue;
                        if(!visitedNodes.Contains(targetNode)){
                            visitOrder.Enqueue(targetNode,newValue);
                        }
                    }
                    
            }
            //Sort to visit the nodes with less distance first.
            visitedNodes.Add(currentNode);
        }
        return distanceList;
    }  
}
