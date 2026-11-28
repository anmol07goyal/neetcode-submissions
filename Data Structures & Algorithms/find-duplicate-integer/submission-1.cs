public class Solution {
    public int FindDuplicate(int[] nums) {
        // using O(n) time and O(1) space complexity
        // this method works cause the nums[i] starts from 1 and not 0.
        while (nums[0] != nums[nums[0]]) {
            //swap both of them
            int tmp = nums[0];
            nums[0] = nums[tmp];
            nums[tmp] = tmp;
        }
        return nums[0];
    }
}