namespace LeetCode.Library.Algorithms;

public class Lc3964Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] diff = new int[n + 1];
        for (int i = 0; i < n; i++) {
            int v = lights[i];
            if (v == 0) continue;
            int start = Math.Max(0, i - v);
            int end = Math.Min(n, i + v + 1);
            diff[start] += 1;
            diff[end] -= 1;
        }
        int[] lit = new int[n];
        int acc = 0;
        for (int i = 0; i < n; i++) {
            acc += diff[i];
            lit[i] = acc;
        }

        int result = 0;
        for (int i = 0; i < n; i++) {
            if (lit[i] == 0) {
                result++;
                int end = Math.Min(n, i + 3);
                for (int j = i; j < end; j++) {
                    lit[j] = 1;
                }
            }
        }
        return result;
    }
}