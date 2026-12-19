namespace LeetCode.Library.Algorithms;

public class Lc1961Solution {
    public bool IsPrefixString(string s, string[] words) {
        int index = 0;
        foreach (var word in words) {
            if (s.Substring(index).StartsWith(word)) {
                index += word.Length;
                if (index == s.Length) return true;
            } else {
                return false;
            }
        }
        return false;
    }
}