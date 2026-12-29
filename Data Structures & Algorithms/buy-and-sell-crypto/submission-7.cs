public class Solution {
    public int MaxProfit(int[] prices) {
        int minV = prices[0];
        int profit = 0;
        for (int i = 1; i < prices.Length; i++) {
            profit = Math.Max(profit, prices[i] - minV);
            minV = Math.Min(minV, prices[i]);
        }
        return profit;
    }
}