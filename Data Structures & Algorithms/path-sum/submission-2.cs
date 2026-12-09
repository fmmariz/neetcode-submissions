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
    public bool HasPathSum(TreeNode root, int targetSum) {
        if(root == null){
            return false;
        }
        return DFS(root, targetSum);
    }

    public bool DFS(TreeNode root, int targetSum){
        if(root == null) return false;
        bool result = (root.left == null && root.right == null) ? (targetSum - root.val == 0) : false;
        bool resultLeft = DFS(root.left, targetSum - root.val);
        bool resultRight = DFS(root.right, targetSum - root.val); 
        return result || resultLeft || resultRight;
    }
}