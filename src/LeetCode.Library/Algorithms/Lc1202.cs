namespace LeetCode.Library.Algorithms;

public class Lc1202Solution {
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs) {
        int n = s.Length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }
        int find(int x) {
            if (parent[x] != x) {
                parent[x] = find(parent[x]);
            }
            return parent[x];
        }
        void union(int x, int y) {
            parent[find(x)] = find(y);
        }
        
        foreach (var pair in pairs) {
            union(pair[0], pair[1]);
        }
        // Roots are in [0, n-1], so arrays avoid hash/heap overhead.
        int[]?[] groups = new int[n][];
        for (int i = 0; i < n; i++)
        {
            int root = find(i);
            var freq = groups[root];
            if (freq is null) {
                freq = new int[26];
                groups[root] = freq;
            }
            freq[s[i] - 'a']++;
        }

        int[] nextChar = new int[n];
        // Build the result by consuming the smallest available char in each component.
        char[] result = new char[n];
        for (int i = 0; i < n; i++)
        {
            int root = find(i);
            var freq = groups[root]!;
            int c = nextChar[root];
            while (c < 26 && freq[c] == 0) {
                c++;
            }
            nextChar[root] = c;
            freq[c]--;
            result[i] = (char)('a' + c);
        }
        return new string(result);
    }
}