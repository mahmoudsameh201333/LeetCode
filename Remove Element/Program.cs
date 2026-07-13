public class Solution
{
    public static int RemoveElement(int[] nums, int val)
    {
       List<int> list = new List<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != val)
            {
                list.Add(nums[i]);
            }
        }
        for (int i = 0; i < list.Count; i++)
        {
            nums[i] = list[i];
        }
        return list.Count;
    }

    public static void Main(string[] args)
    {
        
        int[] nums = { 3, 2, 2, 3 };
        int val = 3;
        Console.WriteLine(RemoveElement(nums,val));
       
    }
}