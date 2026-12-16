public class Solution {
    public int GoodNodes(TreeNode root) {
        return dfs(root, root.val);
    }

    private int dfs(TreeNode node, int maxVal) {
        if (node == null)
            return 0;

        int res = 0;
        if (node.val >= maxVal) {
            res = 1;
            maxVal = node.val;
        }

        res += dfs(node.left, maxVal);
        res += dfs(node.right, maxVal);
        return res;
    }
}