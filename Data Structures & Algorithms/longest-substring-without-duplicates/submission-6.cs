public class Solution {
    public int LengthOfLongestSubstring(string s) {
        HashSet<char> seen = new();
        if (s.Length == 0)
            return 0;
        var max = 0;
        int l = 0, r = 1;
        seen.Add(s[l]);
        while (l < r && r < s.Length) {
            max = Math.Max(r - l, max);
            char c = s[r];
            if (seen.Contains(c)) {
                var tmp = l;
                l = s.IndexOf(c, tmp) + 1;
                while (tmp < l) {
                    seen.Remove(s[tmp]);
                    tmp++;
                }
            }
            r++;
            seen.Add(c);
        }
        return Math.Max(max, seen.Count);
    }
}