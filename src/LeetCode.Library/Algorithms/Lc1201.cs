namespace LeetCode.Library.Algorithms;

public class Lc1201Solution {
    private long Lcm(long x, long y) {
        long a = x, b = y;
        while (b != 0) {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return x / a * y;
    }
    public int NthUglyNumber(int n, int a, int b, int c) {
        long ab = Lcm(a, b);
        long bc = Lcm(b, c);
        long ac = Lcm(a, c);
        long abc = Lcm(ab, c);

        long left = 1, right = 2_000_000_000;
        while (left < right) {
            long mid = left + (right - left) / 2;
            long count = mid / a + mid / b + mid / c - mid / ab - mid / bc - mid / ac + mid / abc;
            if (count < n) left = mid + 1;
            else right = mid;
        }
        return (int)left;
    }
}