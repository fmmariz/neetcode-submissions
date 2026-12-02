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
        List<int> elements = GetFlattenedTree(root);
        int min = 0;
        bool initMin = false;

        Console.WriteLine(string.Join(", ", elements));

        foreach(int element in elements){
            if(!initMin){
                min = element;
                initMin = true;
            }else{
                Console.WriteLine($"{min} >= {element}?");
                if(min >= element){
                    return false;
                }
            }
            min = element;
        }
        return true;
    }

    private List<int> GetFlattenedTree(TreeNode root){
        if(root == null) return new List<int>();
        List<int> left = GetFlattenedTree(root.left);
        List<int> right = GetFlattenedTree(root.right);
        left.Add(root.val);
        left.AddRange(right);
        return left;
    }
}
