namespace LeetCode.Library.Algorithms;

public class Lc2060Solution {
    // Digit runs are at most 3 characters long, so a run's numeric value is at most 999;
    // by induction the pending length difference "d" tracked by dfs never leaves [-MaxDiff, MaxDiff].
    private const int MaxDiff = 999;
    private const int DiffRange = 2 * MaxDiff + 1;
    private string a = string.Empty;
    private string b = string.Empty;
    private int n, m;
    private int rowStride;
    private byte[] memo = [];
    // runLenA[i] / runLenB[j]: length (0-3) of the consecutive digit run starting at that index.
    private int[] runLenA = [];
    private int[] runLenB = [];
    // numA[i * 3 + k] / numB[j * 3 + k]: numeric value of the (k + 1)-digit prefix of the run
    // starting at i/j. Flattened (rather than int[,]) to avoid rectangular-array indexing overhead
    // in the dfs hot path, which can execute hundreds of thousands of times per call.
    private int[] numA = [];
    private int[] numB = [];

    public bool PossiblyEquals(string s1, string s2) {
        a = s1;
        b = s2;
        n = a.Length;
        m = b.Length;
        rowStride = (m + 1) * DiffRange;
        memo = new byte[(n + 1) * rowStride];
        (runLenA, numA) = PrecomputeDigitRuns(a);
        (runLenB, numB) = PrecomputeDigitRuns(b);
        return dfs(0, 0, 0);
    }

    // Scans each string once so expandA/expandB can look up a run's length and prefix values
    // instead of re-parsing the same digits on every dfs call that lands on that index.
    private static (int[] RunLen, int[] Num) PrecomputeDigitRuns(string s) {
        int len = s.Length;
        var runLen = new int[len + 1];
        var num = new int[(len + 1) * 3];
        for (int i = len - 1; i >= 0; i--) {
            if (!char.IsDigit(s[i])) {
                continue;
            }
            runLen[i] = Math.Min(3, runLen[i + 1] + 1);
            int value = 0;
            int baseIdx = i * 3;
            for (int k = 0; k < runLen[i]; k++) {
                value = value * 10 + (s[i + k] - '0');
                num[baseIdx + k] = value;
            }
        }
        return (runLen, num);
    }

    private bool dfs(int i, int j, int d) {
        if (i == n && j == m) {
            return d == 0;
        }
        int idx = i * rowStride + j * DiffRange + d + MaxDiff;
        if (memo[idx] != 0) {
            return memo[idx] == 1;
        }
        bool res;
        if (d == 0) {
            if (i < n && runLenA[i] > 0) {
                res = expandA(i, j, d);
            } else if (j < m && runLenB[j] > 0) {
                res = expandB(i, j, d);
            } else if (i < n && j < m && a[i] == b[j]) {
                res = dfs(i + 1, j + 1, 0);
            } else {
                res = false;
            }
        } else if (d > 0) {
            res = j < m && (runLenB[j] > 0 ? expandB(i, j, d) : dfs(i, j + 1, d - 1));
        } else {
            res = i < n && (runLenA[i] > 0 ? expandA(i, j, d) : dfs(i + 1, j, d + 1));
        }
        memo[idx] = (byte) (res ? 1 : 2);
        return res;
    }

    private bool expandA(int i, int j, int d) {
        int runLen = runLenA[i];
        int baseIdx = i * 3;
        for (int k = 0; k < runLen; k++) {
            if (dfs(i + k + 1, j, d + numA[baseIdx + k])) {
                return true;
            }
        }
        return false;
    }

    private bool expandB(int i, int j, int d) {
        int runLen = runLenB[j];
        int baseIdx = j * 3;
        for (int k = 0; k < runLen; k++) {
            if (dfs(i, j + k + 1, d - numB[baseIdx + k])) {
                return true;
            }
        }
        return false;
    }
}
