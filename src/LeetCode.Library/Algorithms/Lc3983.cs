namespace LeetCode.Library.Algorithms;

public class Lc3983Solution {
    // s can be changed in at most one position before checking if it is a subsequence of t.
    public bool CanMakeSubsequence(string s, string t) {
        if (s.Length > t.Length) {
            return false;
        }

        int exactMatchCount = 0;      // characters of s matched into t using zero substitutions
        int oneEditMatchCount = 0;    // characters of s matched into t using at most one substitution

        for (int j = 0; j < t.Length && oneEditMatchCount < s.Length; j++) {
            char targetChar = t[j];
            int previousExactMatchCount = exactMatchCount;

            if (s[oneEditMatchCount] == targetChar) {
                oneEditMatchCount++;
            }

            // Once the exact-match pointer reaches or passes the one-edit pointer, it is always
            // at least as good, so switch to it and "spend" the substitution at this position.
            if (oneEditMatchCount <= previousExactMatchCount) {
                oneEditMatchCount = previousExactMatchCount + 1;
            }

            if (previousExactMatchCount < s.Length && s[previousExactMatchCount] == targetChar) {
                exactMatchCount++;
            }
        }

        return oneEditMatchCount >= s.Length;
    }
}