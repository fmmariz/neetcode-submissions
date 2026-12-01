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
            visitOrder.TryDequeue(out currentNode, out int nodeDistance);
            if(distanceList[currentNode] <= nodeDistance || distanceList[currentNode] < 0){
                //Console.WriteLine($"{distanceList[currentNode]} <= {nodeDistance}");
                canProceed = true;
                }
            }
            //Console.WriteLine($"{currentNode}");
            for(int j = 0; j < adjacencyList[currentNode].Count(); j++){
                    //Set the distance to all neighbor paths to be self+the distance to them if they are lower than the current min distance
                    int newValue = distanceList[currentNode] + adjacencyList[currentNode][j][2];
                    if(newValue < distanceList[adjacencyList[currentNode][j][1]] || distanceList[adjacencyList[currentNode][j][1]] < 0){
                        distanceList[adjacencyList[currentNode][j][1]] = newValue;
                    }
                    //If it hasn't visited the node yet, add to the possible nodes to visit;
                    if(!visitedNodes.Contains(adjacencyList[currentNode][j][1])){
                        visitOrder.Enqueue(adjacencyList[currentNode][j][1],newValue);
                        }
            }
            //Sort to visit the nodes with less distance first.
            visitedNodes.Add(currentNode);
        }
        return distanceList;
    }  
}
