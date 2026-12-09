namespace Arrays;

/// <summary>
/// Provides methods for common array operations.
/// </summary>
public static class LargestAndSmallest
{
    /// <summary>
    /// Finds the largest and smallest numbers in the given array.
    /// </summary>
    /// <param name="array">The input array of integers.</param>
    /// <returns>
    /// A tuple containing the largest and smallest numbers.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the input array is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the input array is empty.
    /// </exception>
    public static (int Largest, int Smallest) LargestAndSmallestNumberFromArray(int[] array)
    {
        ArgumentNullException.ThrowIfNull(array);

        if (array.Length == 0)
            throw new ArgumentException("Array cannot be empty.", nameof(array));

        int largest = int.MinValue;
        int smallest = int.MaxValue;

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] > largest)
                largest = array[i];

            if (array[i] < smallest)
                smallest = array[i];
        }

        return (largest, smallest);
    }
}