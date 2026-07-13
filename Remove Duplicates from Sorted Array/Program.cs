using System.Collections;

public class Solution
{
    //public static int RemoveDuplicates(int[] nums)
    //{
    //    List<int> nums2 = new List<int>();
    //    for (int i = 0; i < nums.Length; i++)
    //    {
    //        if (i == 0 || nums[i] != nums[i - 1])
    //        {
    //            nums2.Add(nums[i]);
    //        }
    //    }

    //    for (int i = 0; i < nums2.Count; i++)
    //    {
    //        nums[i] = nums2[i]; 
    //    }
    //    Console.WriteLine(string.Join(" ", nums));

    //    return nums2.Count;
    //}
    public static int RemoveDuplicates(int[] nums)
    {
        int[] unique = nums.Distinct().ToArray();
        for (int i = 0; i < unique.Length; i++)
        {
            nums[i] = unique[i];
        }

        return unique.Length;

    }

    public static void Main(string[] args)
    {
        int[] nums = { 1, 1};
        Console.WriteLine(RemoveDuplicates(nums));
        
    }
}