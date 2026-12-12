public class Solution {
    List<int> res = new();
    public List<int> RightSideView(TreeNode root) {
        Dfs(root, 0);
        return res;
    }

    public void Dfs(TreeNode node, int depth) {
        if (node == null)
            return;
            
        if (res.Count == depth)
            res.Add(node.val);

        Dfs(node.right, depth + 1);
        Dfs(node.left, depth + 1);
    }
}
