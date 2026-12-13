public class Solution {
    public List<int> RightSideView(TreeNode root) {
        Queue<TreeNode> q = new();
        List<int> res = new();

        q.Enqueue(root);

        while (q.Count > 0) {
            TreeNode rightSide = null;
            int qLen = q.Count;
            for (int i = 0; i < qLen; i++) {
                var node = q.Dequeue();
                if (node != null) {
                    rightSide = node;
                    q.Enqueue(node.left);
                    q.Enqueue(node.right);
                }
            }
            if (rightSide != null)
                res.Add(rightSide.val);
        }
        return res;
    }
}
