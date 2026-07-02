using System.Reflection.Metadata.Ecma335;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Create an instance of your Solution class
        Solution solver = new Solution();

        // 2. Define your input data
        int[] inputNums = { 3,2,4 };
        int targetValue = 6;

        // 3. Call the method and store the result
        int[] result = solver.TwoSum(inputNums, targetValue);

        // 4. Print the results to the console
        if (result.Length == 2)
        {
            Console.WriteLine($"Indices found: [{result[0]}, {result[1]}]");
            Console.WriteLine($"Values: {inputNums[result[0]]} + {inputNums[result[1]]} = {targetValue}");
        }
        else
        {
            Console.WriteLine("No solution found.");
        }

        // Keeps the console window open
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
public class Solution
{
   


    public int[] TwoSum(int[] nums, int target)
    {
        int[] result = new int[2];
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    result[0] = i;
                    result[1] = j;
                    return result;
                    

                }
              
                

            }   

        }
        
        return new int[0] ;
    }
  


}
