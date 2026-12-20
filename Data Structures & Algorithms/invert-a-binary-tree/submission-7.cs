public class Solution {
    public TreeNode InvertTree(TreeNode root) {
        return DFS(root);
    }

    TreeNode DFS(TreeNode root) {
        if (root == null)
            return null;

        var tmp = root.left;
        root.left = root.right;
        root.right = tmp;
        DFS(root.left);
        DFS(root.right);
        return root;
    }
}