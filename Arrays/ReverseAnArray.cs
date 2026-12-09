
namespace Arrays;

/// <summary>
/// Provides methods to perform array reversal operations.
/// </summary>
public static class ReverseAnArray
{
    /// <summary>
    /// Reverses the elements of the specified integer array in place.
    /// </summary>
    /// <param name="array">
    /// The integer array whose elements need to be reversed.
    /// </param>
    /// <returns>
    /// The same array with its elements in reverse order.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the input array is null.
    /// </exception>
    public static int[] Reverse(int[] array)
    {
        ArgumentNullException.ThrowIfNull(array);

        int left = 0;
        int right = array.Length - 1;

        while (left < right)
        {
            (array[left], array[right]) =
                (array[right], array[left]);

            left++;
            right--;
        }

        return array;
    }
}
