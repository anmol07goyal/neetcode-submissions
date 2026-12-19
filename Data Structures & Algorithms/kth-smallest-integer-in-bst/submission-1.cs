public class Solution {
    public int KthSmallest(TreeNode root, int k) {
        var arr = new List<int>();
        dfs(root, arr);
        return arr[k - 1];
    }
    void dfs(TreeNode node, List<int> arr) {
        if (node == null)
            return;
        dfs(node.left, arr);
        arr.Add(node.val);
        dfs(node.right, arr);
    }
}