public class Solution {
    public bool IsValidBST(TreeNode root) {
        return IsValid(root, int.MinValue, int.MaxValue);
    }

    bool IsValid(TreeNode node, int leftBound, int rightBound) {
        if (node == null)
            return true;
        if (!(leftBound < node.val && node.val < rightBound))
            return false;
        return IsValid(node.left, leftBound, node.val) && 
               IsValid(node.right, node.val, rightBound);
    }
}