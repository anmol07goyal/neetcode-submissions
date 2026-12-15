public class Solution {
    public string Encode(IList<string> strs) {
        StringBuilder res = new();
        foreach (var str in strs) 
            res.Append(str.Length).Append('#').Append(str);
        return res.ToString();
    }

    public List<string> Decode(string s) {
        var res = new List<string>();
        int pointer = 0;
        int sLen = s.Length;
        while (pointer < sLen) {
            int hashIndex = s.IndexOf('#', pointer);
            int len = int.Parse(s.Substring(pointer, hashIndex - pointer));
            var str = s.Substring(hashIndex + 1, len);
            pointer = hashIndex + len + 1;
            res.Add(str);
        }
        return res;
    }
}