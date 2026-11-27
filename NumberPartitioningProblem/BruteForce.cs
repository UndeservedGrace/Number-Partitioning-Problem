namespace NumberPartitioningProblem;
public class BruteForce : IPartitionable
{
    public long Partition(int[] arr)
    {
        if (arr == null) throw new ArgumentNullException(nameof(arr));
        if (arr.Length == 0) return 0;
        
        return Minimum(arr, 0, 0);
    }

    // checks every possible combination to find smallest diff
    // diff = (sum of subset A) - (sum of subset B) so far
    private static long Minimum(int[] arr, int index, long diff)
    {
        if (index >= arr.Length)
            return Math.Abs(diff);
        
        long putInA = Minimum(arr, index + 1, diff + arr[index]);
        long putInB = Minimum(arr, index + 1, diff - arr[index]);
        return Math.Min(putInA, putInB);
    }
}