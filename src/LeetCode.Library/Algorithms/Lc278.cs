namespace LeetCode.Library.Algorithms;

public class Lc278Solution {
    private int firstBadVersion;
    public Lc278Solution(int firstBadVersion) {
        this.firstBadVersion = firstBadVersion;
    }
    private bool IsBadVersion(int version) {
        return version >= firstBadVersion;
    }
    public int FirstBadVersion(int n) {
        int left = 1, right = n;
        while (left < right) {
            int mid = left + (right - left) / 2;
            if (IsBadVersion(mid)) {
                right = mid;
            } else {
                left = mid + 1;
            }
        }
        return left;
    }
}