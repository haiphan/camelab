namespace LeetCode.Library.Algorithms;

public class Lc3884Solution {
    public int FirstMatchingIndex(string s) {
        int l = 0, r = s.Length - 1;
        while (l <= r) {
            if (s[l] == s[r]) {
                return l;
            }
            l++;
            r--;
        }
        return -1;
    }
}