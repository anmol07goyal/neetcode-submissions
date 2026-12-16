public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int len = nums.Length;
        var left = new int[len];
        var right = new int[len];
        var res = new int[len];
        left[0] = nums[0];
        right[len - 1] = nums[len - 1];

        for (int i = 1; i < len; i++) 
            left[i] = left[i - 1] * nums[i];

        for (int i = len - 2; i >= 0; i--) 
            right[i] = right[i + 1] * nums[i];

        res[0] = right[1];
        res[len - 1] = left [len - 2];
        for (int i = 1; i < len - 1; i++)
            res[i] = left[i - 1] * right[i + 1];

        return res;
    }
}