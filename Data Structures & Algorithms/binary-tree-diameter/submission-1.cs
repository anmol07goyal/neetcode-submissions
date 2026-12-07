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
    public int DiameterOfBinaryTree(TreeNode root) {
        int max = 0;
        FindMax(root, ref max);
        return max;
    }

    public int FindMax(TreeNode node, ref int max) {
        if (node == null)
            return 0;

        int lh = FindMax(node.left, ref max);
        int rh = FindMax(node.right, ref max);

        max = Math.Max(max, lh + rh);

        return 1 + Math.Max(lh, rh);
    }
}