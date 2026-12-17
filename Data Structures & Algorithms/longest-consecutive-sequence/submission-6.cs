public class Solution {
    public int LongestConsecutive(int[] nums) {
        if (nums.Length == 0)
            return 0;

        var res = 1;
        var seen = new HashSet<int>();
        var start = new List<int>();

        foreach (var n in nums) seen.Add(n);

        foreach (var s in seen) {
            if (!seen.Contains(s - 1))
                start.Add(s);
        }

        foreach (var n in start) {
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