public class Program
{
    public static void Main(string[] args)
    {
        Solution solution = new Solution();
        string s = Console.ReadLine();
        Console.WriteLine(solution.RomanToInt(s));

    }
    public class Solution
    {
        public int RomanToInt(string s)
        {
            

            Dictionary<char, int> map = new Dictionary<char, int>
            {
               {'I', 1},
               {'V', 5},
               {'X', 10},
               {'L', 50},
               {'C', 100},
               {'D', 500},
               {'M', 1000}


            };


            int total = 0;

            for (int i = 0; i < s.Length; i++)
            {
                int currentVal = map[s.ToUpper()[i]];

                if (i + 1 < s.Length && map[s.ToUpper()[i + 1]] > currentVal)
                {
                    
                    total -= currentVal;
                }
                else
                {
                    
                    total += currentVal;
                }








            }
            return total;
        }
    }
}

