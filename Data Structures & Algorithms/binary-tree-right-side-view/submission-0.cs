public class Solution {
    List<List<int>> store = new();
    public List<int> RightSideView(TreeNode root) {
        Dfs(root, 0);
        List<int> res = new();
        foreach (var s in store) 
            res.Add(s[s.Count - 1]);
        return res;
    }

    public void Dfs(TreeNode node, int depth) {
        if (node == null)
            return;
        if (store.Count == depth)
            store.Add(new List<int>());

        store[depth].Add(node.val);
        Dfs(node.left, depth + 1);
        Dfs(node.right, depth + 1);
    }
}
