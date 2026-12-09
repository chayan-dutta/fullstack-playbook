namespace Arrays;

public static class FindDuplicate
{

    /// <summary>
    /// Finds all duplicate occurrences of numbers in the given array.
    /// A number is considered a duplicate if it has appeared previously.
    /// </summary>
    /// <param name="arr">The input array of integers.</param>
    /// <returns>
    /// An array containing duplicate numbers in the order they are encountered.
    /// Returns an empty array if no duplicates are found.
    /// </returns>
    public static int[] DuplicateNumbers(int[] arr)
    {
        HashSet<int> uniqueStore = [];
        List<int> duplicates = [];

        foreach (int n in arr)
        {
            if (!uniqueStore.Add(n))
                duplicates.Add(n);
        }

        return duplicates.ToArray();
    }

}
