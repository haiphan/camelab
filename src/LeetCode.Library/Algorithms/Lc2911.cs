namespace LeetCode.Library.Algorithms;

public class Lc2911Solution {
    private int outerDiff(String s, int i, int j, int d) {  // mismatches between the outermost pair of blocks of s[i:j]
        int changes = 0;
        for (int t = 0; t < d; t++)
        {
            if (s[i + t] != s[j - d + t])
            {
                changes++;
            }
        }
        return changes;
    }

    private int extend(int[] best, int[][] cost, int j) {  // the newest piece s[i:j] starts at an old cut i and gets at least 2 letters
        int min = int.MaxValue;
        for (int i = 0; i < j - 1; i++)
        {
            int candidate = best[i] + cost[i][j];
            if (candidate < min)
            {
                min = candidate;
            }
        }
        return min;
    }
    public int MinimumChanges(string s, int k) {
        int n = s.Length, inf = int.MaxValue / 2;
        int[][] cost = new int[n + 1][];  // cost[i][j]: changes to make s[i:j] a semi-palindrome (best over every d)
        int[][] costForD = new int[n + 1][];  // costForD[i][j]: changes to peel s[i:j] in blocks of the current d
        for (int i = 0; i <= n; i++)
        {
            cost[i] = new int[n + 1];
            costForD[i] = new int[n + 1];
            for (int j = 0; j <= n; j++)
            {
                cost[i][j] = inf;
            }
        }
        for (int d = 1; 2 * d <= n; d++)
        {
            for (int length = 2 * d; length <= n; length += d)  // every length that d divides, with d < length
            {
                for (int i = 0, j = length; j <= n; i++, j++)
                {
                    // the inner part s[i+d:j-d] was already peeled for this d when it was shorter, so reuse it
                    // instead of re-scanning every layer from scratch (that inner part is 0 while it is too short to peel)
                    int innerLength = length - 2 * d;
                    int innerCost = innerLength >= 2 * d ? costForD[i + d][j - d] : 0;
                    int peeled = outerDiff(s, i, j, d) + innerCost;
                    costForD[i][j] = peeled;
                    cost[i][j] = Math.Min(cost[i][j], peeled);
                }
            }
        }
        int[] best = new int[n + 1];  // best[j]: the fewest changes for s[:j] cut into the pieces placed so far
        Array.Fill(best, inf);
        best[0] = 0;
        for (int pieces = 1; pieces < k; pieces++) {  // every piece but the last
            int[] next = new int[n + 1];
            Array.Fill(next, inf);
            for (int j = 2 * pieces; j <= n - 2 * (k - pieces); j++)  // 2 letters for each piece, placed or still to come
            {
                next[j] = extend(best, cost, j);
            }
            best = next;
        }
        return extend(best, cost, n);  // the last piece ends at n
    }
}