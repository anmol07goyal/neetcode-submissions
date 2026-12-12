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
    public List<List<int>> LevelOrder(TreeNode root) {
        var res = new List<List<int>>();

        if (root == null)
            return res;

        var store = new Queue<TreeNode>();
        store.Enqueue(root);

        while (store.Count > 0) {
            var list = new List<int>();
            var count = store.Count;
            for (int i = 0; i < count; i++) {
                var node = store.Dequeue();
                list.Add(node.val);
                if (node.left != null)
                    store.Enqueue(node.left);
                if (node.right != null)
                    store.Enqueue(node.right);
            }

            res.Add(list);
        }

        return res;
    }
}