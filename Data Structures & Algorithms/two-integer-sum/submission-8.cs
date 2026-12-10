public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> seen = new();
        for (int i = 0; i < nums.Length; i++) seen[nums[i]] = i;

        for (int i = 0; i < nums.Length; i++) {
            var other = target - nums[i];
            if (seen.ContainsKey(other) && seen[other] != i)
                return [i, seen[other]];
        }
        return [0, 0];
    }
}