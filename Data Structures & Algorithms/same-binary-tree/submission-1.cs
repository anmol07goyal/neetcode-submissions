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
        Queue<TreeNode> q1 = new();
        Queue<TreeNode> q2 = new();
        q1.Enqueue(p);
        q2.Enqueue(q);
        while (q1.Count > 0 && q2.Count > 0) {
            for (int i = q1.Count; i > 0; i--) {
                var node1 = q1.Dequeue();
                var node2 = q2.Dequeue();

                if (node1 == null && node2 == null)
                    continue;
                if (node1 == null || node2 == null || node1.val != node2.val)
                    return false;
                q1.Enqueue(node1.left);
                q1.Enqueue(node1.right);
                q2.Enqueue(node2.left);
                q2.Enqueue(node2.right);
            }
        }
        return true;
    }
}