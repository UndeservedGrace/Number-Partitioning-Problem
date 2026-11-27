namespace NumberPartitioningProblem;
public class LongestProcessingTimeFirst : IPartitionable
{
    public long Partition(int[] arr)
    {
        if (arr == null) throw new ArgumentNullException(nameof(arr));
        if (arr.Length == 0) return 0;

        // dif = (sum of subset A) - (sum of subset B)
        long dif = 0;

        int[] copy = (int[])arr.Clone();
        Array.Sort(copy); // No sort desc option, iterate from the end to accomplish this.

        for (int i = copy.Length - 1; i >= 0; i--)
        {
            if (dif >= 0)
                dif -= copy[i]; // A is larger or equal, so place in B
            else
                dif += copy[i]; // B is larger, so place in A
        }
        return Math.Abs(dif);
    }
}