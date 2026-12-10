public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;
        var seen = new int[26];
       
        foreach (char c in s) 
            seen[c - 'a']++;
        
        foreach (char c in t) 
            seen[c - 'a']--;
        
        foreach (int i in seen)
            if (i != 0)
                return false;
        
        return true;
    }
}
