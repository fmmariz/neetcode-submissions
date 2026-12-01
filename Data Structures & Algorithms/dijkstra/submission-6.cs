public class Solution {
    public Dictionary<int, int> ShortestPath(int n, List<List<int>> edges, int src) {
        //Initialize with "infinite" distance
        Dictionary<int,int> distanceList = new();
        for(int i = 0; i < n; i++){
            distanceList[i] = -1;
        }

        //The initial node is always the one with 0 distance to get to
        distanceList[src] = 0;

        //Visit Order
        List<int> visitedNodes = new();
        List<int[]> visitOrder = new();
        visitOrder.Add([src, 0]);

        //Start going down the graph, for each node that exists
        while(visitOrder.Count > 0){
            //Pop the lowest distance available node
            int currentNode = visitOrder[0][0];
            visitOrder.Remove(visitOrder[0]);
            for(int j = 0; j < edges.Count; j++){
                if(edges[j][0] == currentNode){
                    //Set the distance to all neighbor paths to be self+the distance to them if they are lower than the current min distance
                    int newValue = distanceList[currentNode] + edges[j][2];
                    if(newValue < distanceList[edges[j][1]] || distanceList[edges[j][1]] < 0){
                        distanceList[edges[j][1]] = newValue;
                    }
                    //If it hasn't visited the node yet, add to the possible nodes to visit;
                    if(!visitedNodes.Contains(edges[j][1])){
                        bool newNode = true;
                        for(int i = 0; i < visitOrder.Count(); i++){
                            if(visitOrder[i][0] == edges[j][1] && visitOrder[i][1] > newValue){
                                visitOrder[i][1] = newValue;
                                newNode = false;
                            }
                        }
                        if(newNode){
                            visitOrder.Add([edges[j][1],newValue]);
                        }
                    }
                }
            }
            //Sort to visit the nodes with less distance first.
            visitOrder.Sort((a,b) => a[1] - b[1]);
            visitedNodes.Add(currentNode);
        }
        return distanceList;
    }  
}
