public class Solution {
    public int MaxArea(int[] heights) {
        int max = 0;
        int n = heights.Length;
        int l = 0, r = n - 1;

        while (l < r) {
            var area = (r - l) * Math.Min(heights[l], heights[r]);
            max = Math.Max(area, max);
            if (heights[l] < heights[r])
                l++;
            else
                r--;
        }
        return max;
    }
}