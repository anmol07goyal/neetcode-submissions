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
        Stack<(TreeNode, TreeNode)> store = new();
        store.Push((p, q));

        while (store.Count > 0) {
            var (nodeP, nodeQ) = store.Pop();
            if (nodeP == null && nodeQ == null)
                continue;
            if (nodeP == null || nodeQ == null || nodeP.val != nodeQ.val)
                return false;

            store.Push((nodeP.left, nodeQ.left));
            store.Push((nodeP.right, nodeQ.right));
        }
        return true;
    }
}
