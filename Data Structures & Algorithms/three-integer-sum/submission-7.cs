public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        int n = nums.Length;
        List<List<int>> res = new();

        for (int i = 0; i < n; i++) {
            if (i > 0 && nums[i] == nums[i - 1])
                continue;
            int l = i + 1;
            int r = n - 1;
            while (l < r) {
                int sum = nums[i] + nums[l] + nums[r];
                if (sum > 0) {
                    r--;
                    continue;
                } else if (sum < 0) {
                    l++;
                    continue;
                } else {
                    res.Add([nums[i], nums[l], nums[r]]);
                    l++;
                    r--;
                    while (l < r && nums[l - 1] == nums[l]) l++;
                }
            }
        }
        return res;
    }
}