public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var freq = new Dictionary<int, int>();
        int n = nums.Length;
        int[] res = new int[k];
        foreach (var i in nums) {
            freq[i] = freq.GetValueOrDefault(i) + 1;
        }
        var bucket = new List<int>[n];
        for (var i = 0; i < n; i++) {
            bucket[i] = new List<int>();
        }

        foreach (var f in freq) {
            bucket[f.Value - 1].Add(f.Key);
        }

        for (int i = n - 1; i >= 0 && k > 0; i--) {
            foreach (var b in bucket[i]) {
                res[k - 1] = b;
                k--;
            }
        }
        return res;
    }
}