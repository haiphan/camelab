namespace LeetCode.Library.Algorithms;

public class Lc2262Solution {
    public long AppealSum(string s) {
        long result = 0;
        long endingAppeal = 0;
        Span<int> last = stackalloc int[26];
        last.Clear();
        for (int i = 0; i < s.Length; i++) {
            int c = s[i] - 'a';
            endingAppeal += i + 1 - last[c];
            last[c] = i + 1;
            result += endingAppeal;
        }
        return result;
    }
}