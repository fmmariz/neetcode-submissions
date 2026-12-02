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
    public bool IsValidBST(TreeNode root) {
        int min = -1000000000;
        int max = 1000000000;
        
        return WithinThresholds(min, root.val, root.left) && WithinThresholds(root.val, max, root.right);
    }

    public bool WithinThresholds(int min, int max, TreeNode root){
        if(root == null) return true;
        if(root.val >= max || root.val <= min){
            return false;
        }
        return WithinThresholds(min, root.val, root.left) && WithinThresholds(root.val, max, root.right);
    }

}
