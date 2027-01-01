public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var seen = new HashSet<char>();
        int n = s.Length;
        int l = 0;
        int res = 0;
        for (int i = 0; i < n; i++) {
            while (seen.Contains(s[i])) {
                seen.Remove(s[l]);
                l++;
            }
            seen.Add(s[i]);
            res = Math.Max(res, i - l + 1);
        }
        return res;
    }
}
