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
    public bool IsBalanced(TreeNode root) {
        bool isBalanced = true;
        FindHeight(root, ref isBalanced);
        return isBalanced;
    }

    public int FindHeight(TreeNode node, ref bool isBalance) {
        if (node == null)
            return 0;

        int lh = FindHeight(node.left, ref isBalance);
        int rh = FindHeight(node.right, ref isBalance);
        
        if (Math.Abs(lh - rh) > 1)
            isBalance = false;

        return 1 + Math.Max(lh, rh);
    }
}