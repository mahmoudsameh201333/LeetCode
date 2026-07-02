public class program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        Console.WriteLine(solution.IsValid("([])"));
    }
    public class Solution
    {
        public bool IsValid(string s)
        {
            Dictionary<char, char> map = new Dictionary<char, char> {
            { ')', '(' },
            { '}', '{' },
            { ']', '[' }
        };

            Stack<char> stack = new Stack<char>();

            foreach (char c in s)
            {
                if (map.ContainsKey(c))
                {
                    char topelem = c;
                    if (topelem != map[c])
                    {
                        return false;
                    }





                }
                else { stack.Push(c); }
                return false;
            }
        }
    }
}