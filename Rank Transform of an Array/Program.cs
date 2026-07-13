public class Program
{
    //public static int[] ArrayRankTransform(int[] arr)
    //{
    //    int[] originalarr = (int[])arr.Clone();
    //    int[] therank = (int[])arr.Clone();
    //    Array.Sort(arr);
    //    int rank = 1;

    //    for (int i = 0; i < arr.Length; i++)
    //    {
    //        if (i > 0)
    //        {
    //            if (arr[i] == arr[i - 1])
    //                continue; 

    //            rank++; 
    //        }

    //        for (int j = 0; j < originalarr.Length; j++)
    //        {
    //            if (arr[i] == originalarr[j])
    //            {
    //                therank[j] = rank;
    //            }
    //        }
    //    }

    //    return therank;

    //}

    public static int[] ArrayRankTransform(int[] arr)
    {
        int[] originalarr = (int[])arr.Clone();
        Array.Sort(arr);
        int currentRank = 1;
        Dictionary<int, int> rank = new Dictionary<int, int>();
       for(int i = 0; i < arr.Length; i++)
        {
            if (!rank.ContainsKey(arr[i]))
            {
                rank[arr[i]] = currentRank;
                currentRank++;
            }
        }
        int[] result = new int[originalarr.Length];

        for (int i = 0; i < originalarr.Length; i++)
        {
            result[i] = rank[originalarr[i]];
        }

        return result;

    }
    public static void Main(string[] args)
    {
        int[] result = ArrayRankTransform(new int[] { 100, 100, 100 });

        Console.WriteLine(string.Join(", ", result));
    }
}