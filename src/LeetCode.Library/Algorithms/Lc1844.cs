namespace LeetCode.Library.Algorithms;

public class Lc1844Solution {
    public string ReplaceDigits(string s) {
        var chars = s.ToCharArray();
        for (int i = 1; i < chars.Length; i += 2) {
            chars[i] = (char)(chars[i - 1] + (chars[i] - '0'));
        }
        return new string(chars);
    }
}