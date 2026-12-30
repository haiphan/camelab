using System.Numerics;

namespace LeetCode.Library.Algorithms;

public class Lc2053Solution {
    // Multiplicative (Fibonacci) hashing constant for spreading keys across table slots.
    private const uint GoldenRatio = 0x9E3779B9;

    public string KthDistinct(string[] arr, int k) {
        int n = arr.Length;
        // Open-addressing table sized to a power of two with load factor <= 0.5.
        int capacity = 2;
        while (capacity < n * 2) {
            capacity <<= 1;
        }
        int mask = capacity - 1;
        int shift = 32 - BitOperations.TrailingZeroCount(capacity);

        var keys = new int[capacity];
        var occupied = new bool[capacity];
        var unique = new bool[capacity];
        var slots = new int[n];

        for (int i = 0; i < n; i++) {
            // Bijective base-26 encoding (digits 1..26): every string of length 1..5 over
            // lowercase letters maps to a distinct integer, so no two different strings can
            // ever share a key.
            int code = 1;
            foreach (char c in arr[i]) {
                code = code * 26 + (c - 'a' + 1);
            }

            int idx = (int)((uint)code * GoldenRatio >> shift);
            while (occupied[idx] && keys[idx] != code) {
                idx = (idx + 1) & mask;
            }
            if (!occupied[idx]) {
                keys[idx] = code;
                occupied[idx] = true;
                unique[idx] = true;
            } else {
                unique[idx] = false;
            }
            slots[i] = idx;
        }

        int distinctIndex = 0;
        for (int i = 0; i < n; i++) {
            if (unique[slots[i]]) {
                distinctIndex++;
                if (distinctIndex == k) {
                    return arr[i];
                }
            }
        }
        return "";
    }
}
