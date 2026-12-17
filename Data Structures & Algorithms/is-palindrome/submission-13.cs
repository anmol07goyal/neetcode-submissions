public class Solution {
    public bool IsPalindrome(string s) {
        if (s.Length == 1)
            return true;
        
        int l = 0, r = s.Length - 1;

        while (l < r) {
            while (l < r && !isAlphaNum(s[l])) 
                l++;
            while (l < r && !isAlphaNum(s[r])) 
                r--;
            if (char.ToLower(s[l]) != char.ToLower(s[r]))
                return false;
            l++;
            r--;
        }
        return true;
    }

    bool isAlphaNum(char ch) {
        return ((ch >= 'a' && ch <= 'z') || 
                (ch >= 'A' && ch <= 'Z') || 
                (ch >= '0' && ch <= '9'));
    }
}