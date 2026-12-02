using UnityEngine;

public static class ArrayExtensions
{
    // Shuffles the array in-place (modifies the original)
    public static void Shuffle<T>(this T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            // Random.Range with ints is max-exclusive, so i + 1 includes i
            int randomIndex = Random.Range(0, i + 1);
            
            // Swap elements
            (array[i], array[randomIndex]) = (array[randomIndex], array[i]);
        }
    }
}
