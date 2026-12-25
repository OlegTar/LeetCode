/*
Given an integer n, return the least number of perfect square numbers that sum to n.

A perfect square is an integer that is the square of an integer; in other words, it is the product of some integer with itself. For example, 1, 4, 9, and 16 are perfect squares while 3 and 11 are not.

 

Example 1:

Input: n = 12
Output: 3
Explanation: 12 = 4 + 4 + 4.
Example 2:

Input: n = 13
Output: 2
Explanation: 13 = 4 + 9.
 

Constraints:

1 <= n <= 104
*/
public class Solution {
    public int NumSquares(int n) {
        var squares = new List<int>();
        var set = new HashSet<int>();
        var memo = new Dictionary<int, int>();
        for (var i = 1; i * i <= n; i++)
        {
            squares.Add(i * i);
            set.Add(i * i);
        }

        return Solve(squares, set, memo, n);
    }

    public int Solve(List<int> squares, HashSet<int> set, Dictionary<int, int> memo, int n)
    {
        if (memo.TryGetValue(n, out var memoResult))
        {
            return memoResult;
        }

        if (set.Contains(n))
        {
            return 1;
        }

        if (n == 0)
        {
            return 0;
        }

        var len = squares.Count;
        var max = n;
        var i = len - 1;
        for (; i >= 0; i--)
        {
            if (squares[i] <= n)
            {
                break;
            } 
        }
        
        var result = 1 + Solve(squares, set, memo, n - squares[i]);
        for (i--; i >= 0; i--)
        {
            result = Math.Min(result, 1 + Solve(squares, set, memo, n - squares[i]));
        }
        memo[n] = result;
        return result;
    }
}
