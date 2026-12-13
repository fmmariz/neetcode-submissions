/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public bool IsSameTree(TreeNode p, TreeNode q) {
        Queue<int?> _vals = new();
        Traverse(p, _vals);
        return Check(q, _vals);
    }

    public void Traverse(TreeNode node, Queue<int?> currently){
        if(node == null){
            currently.Enqueue(null);
            return;}
        currently.Enqueue(node.val);
        Traverse(node.left, currently);
        Traverse(node.right, currently);
    }

    public bool Check(TreeNode node,Queue<int?> currently){
       // Console.WriteLine($"{(node != null? node.val : "NULL")}");
        if(currently.TryDequeue(out int? value)){
            if(value == null && node == null) return true;
            if(value == null && node != null) return false;
            if(value != null && node == null) return false;
            if(value != node.val) return false;
            return Check(node.left, currently) && Check(node.right, currently);
        }
        return false;
    }
}
