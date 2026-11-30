public class Solution {
    public int MaxProfit(int[] prices) {
        int minV = prices[0], maxP = 0;
        int n = prices.Length;
        for (int i = 1; i < n; i++) {
            maxP = Math.Max(maxP, prices[i] - minV);
            minV = Math.Min(minV, prices[i]);
        }

        return maxP;
    }
}