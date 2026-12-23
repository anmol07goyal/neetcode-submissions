public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int len = nums.Length;
        var pre = new int[len];
        var post = new int[len];
        pre[0] = 1;
        post[len - 1] = 1;

        for (int i = 1; i < len; i++) 
            pre[i] = nums[i - 1] * pre[i - 1];
        
        for (int i = len - 2; i >= 0; i--) 
            post[i] = nums[i + 1] * post[i + 1];

        for (int i = 0; i < len; i++)
            nums[i] = pre[i] * post[i];
        
        return nums;
    }
}