namespace LeetCode.Library.Algorithms;

public class Lc2301Solution {
    private const int AlphabetSize = 128;

    // Shift-AND (Bitap) string matching: bit j of the rolling state is set when
    // sub[0..j] matches the suffix of s ending at the current position, so a
    // match is a single word-parallel scan instead of an O(n * m) nested loop.
    public bool MatchReplacement(string s, string sub, char[][] mappings) {
        int n = s.Length, m = sub.Length;
        int wordCount = (m + 63) / 64;

        // positionsByChar[c] lists the indices j where sub[j] == c, so a mapping
        // old -> new can mark every compatible pattern position for 'new' in one pass.
        List<int>[] positionsByChar = new List<int>[AlphabetSize];
        for (int j = 0; j < m; j++) {
            char c = sub[j];
            positionsByChar[c] ??= [];
            positionsByChar[c].Add(j);
        }

        ulong[][] mask = new ulong[AlphabetSize][];
        for (int j = 0; j < m; j++) {
            SetMaskBit(mask, sub[j], j, wordCount);
        }
        foreach (var mapping in mappings) {
            char from = mapping[0], to = mapping[1];
            if (positionsByChar[from] is { } positions) {
                foreach (int j in positions) {
                    SetMaskBit(mask, to, j, wordCount);
                }
            }
        }

        ulong[] state = new ulong[wordCount];
        int topWord = (m - 1) / 64;
        ulong topBit = 1UL << ((m - 1) % 64);
        for (int i = 0; i < n; i++) {
            ulong[] charMask = mask[s[i]];
            ulong carry = 1;
            for (int w = 0; w < wordCount; w++) {
                ulong shifted = (state[w] << 1) | carry;
                carry = state[w] >> 63;
                state[w] = charMask is null ? 0 : shifted & charMask[w];
            }
            if ((state[topWord] & topBit) != 0) {
                return true;
            }
        }
        return false;
    }

    private static void SetMaskBit(ulong[][] mask, char c, int bit, int wordCount) {
        mask[c] ??= new ulong[wordCount];
        mask[c][bit / 64] |= 1UL << (bit % 64);
    }
}