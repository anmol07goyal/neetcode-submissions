public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> seen = new();
        var res = new List<List<string>>();
        foreach (var s in strs) {
            var freq = GetFreq(s);
            if (!seen.ContainsKey(freq))
                seen[freq] = new List<string>();
            seen[freq].Add(s);
        }

        foreach (var s in seen) 
            res.Add(s.Value);

        return res;
    }

    public string GetFreq(string str) {
        var freq = new int[26];
        foreach (char c in str) 
            freq[c - 'a']++;
        return string.Join(",", freq);
    }
}
