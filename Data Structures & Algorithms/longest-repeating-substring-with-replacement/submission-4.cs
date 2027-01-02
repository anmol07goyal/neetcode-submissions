public class Solution {
    public int CharacterReplacement(string s, int k) {
        var seen = new Dictionary<char, int>();
        int l = 0;
        int maxF = 0;
        int maxLen = 0;
        for (int r = 0; r < s.Length; r++) {
            char c = s[r];
            seen[c] = seen.GetValueOrDefault(c, 0) + 1;
            maxF = Math.Max(maxF, seen[c]);
            if (r - l + 1 - maxF > k) {
                seen[s[l]]--;
                l++;
            }
            if (r - l + 1 - maxF <= k)
                maxLen = Math.Max(maxLen, r - l + 1);
        }
        return maxLen;
    }
}