public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int len = nums.Length;
        var left = new int[len];
        var right = new int[len];

        left[0] = 1;
        right[len - 1] = 1;

        for (int i = 1; i < len; i++) 
            left[i] = left[i - 1] * nums[i - 1];

        for (int i = len - 2; i >= 0; i--) 
            right[i] = right[i + 1] * nums[i + 1];

        for (int i = 0; i < len; i++) 
            nums[i] = left[i] * right[i];

        return nums;
    }
}