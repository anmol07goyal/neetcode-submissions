public class Solution {
    public bool IsValidBST(TreeNode root) {
        return IsValid(root, long.MinValue, long.MaxValue);
    }

    bool IsValid(TreeNode node, long leftBound, long rightBound) {
        if (node == null)
            return true;
        if (!(leftBound < node.val && node.val < rightBound))
            return false;
        return IsValid(node.left, leftBound, node.val) && 
               IsValid(node.right, node.val, rightBound);
    }
}