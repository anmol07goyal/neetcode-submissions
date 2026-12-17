public class Solution {
    public int LongestConsecutive(int[] nums) {
        if (nums.Length == 0)
            return 0;

        var res = 1;
        var seen = new HashSet<int>(nums);

        foreach (var n in seen) {
            if (seen.Contains(n - 1))
                continue;
            int search = n + 1;
            int max = 1;
            while (seen.Contains(search)) {
                search++;
                max++;
            }
            res = Math.Max(res, max);
        }
        return res;
    }
}