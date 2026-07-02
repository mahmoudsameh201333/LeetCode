using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        Console.WriteLine(solution.IsPalindrome(51));

    }
}

public class Solution
{
    public bool IsPalindrome(int x)
    {
      string y=  x.ToString();
      
        string reversed = new string(y.Reverse().ToArray());
        return y == reversed;


    }
}