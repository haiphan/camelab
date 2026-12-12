namespace LeetCode.Library.Algorithms;

public class Lc3732Solution {
    public long MaxProduct(int[] nums) {
        long REPLACE = 100000;
        int big1 = 0, big2 = 0;
        foreach (var num in nums) {
            int v = Math.Abs(num);
            if (v > big1) {
                big2 = big1;
                big1 = v;
            } else if (v > big2) {
                big2 = v;
            }
        }

        return (long)big1 * big2 * REPLACE;
    }
}