namespace LeetCode.Library.Algorithms;

public class Lc2086Solution {
    public int MinimumBuckets(string hamsters) {
        int n = hamsters.Length;
        int buckets = 0;
        // Index of the '.' most recently claimed as a bucket; lets the next house
        // detect the "H.H" pattern (shared bucket) without a separate lookahead pass.
        int bucketAt = -1;
        for (int i = 0; i < n; i++) {
            if (hamsters[i] != 'H') { continue; }
            if (i > 0 && bucketAt == i - 1) { continue; } // already covered by previous house's bucket
            if (i + 1 < n && hamsters[i + 1] == '.') {
                buckets++;
                bucketAt = i + 1;
            } else if (i > 0 && hamsters[i - 1] == '.') {
                buckets++;
                bucketAt = i - 1;
            } else {
                return -1;
            }
        }
        return buckets;
    }
}