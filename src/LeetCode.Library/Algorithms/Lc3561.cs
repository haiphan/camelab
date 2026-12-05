namespace LeetCode.Library.Algorithms;

public class Lc3561Solution {
    private bool IsConsecutive(char a, char b) {
        int dist = Math.Abs(a - b);
        return dist == 1 || dist == 25;
    }
    public string ResultingString(string s) {
        int n = s.Length;
        Stack<char> stack = new Stack<char>();
        foreach (char c in s) {
            if (stack.Count > 0 && IsConsecutive(stack.Peek(), c)) {
                stack.Pop();
            } else {
                stack.Push(c);
            }
        }
        char[] result = stack.ToArray();
        Array.Reverse(result);
        return new string(result);
    }
}