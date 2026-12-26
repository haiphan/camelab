namespace LeetCode.Library.Algorithms;

public class Lc3842Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        Span<bool> isOn = stackalloc bool[101];
        foreach (var bulb in bulbs) {
            isOn[bulb] = !isOn[bulb];
        }

        var result = new List<int>();
        for (int i = 1; i < 101; i++) {
            if (isOn[i]) result.Add(i);
        }
        return result;
    }
}