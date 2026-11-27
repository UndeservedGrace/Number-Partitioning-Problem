namespace NumberPartitioningProblem;
public class KarmarkarKarp : IPartitionable
{
    public long Partition(int[] arr)
    {
        if (arr == null) throw new ArgumentNullException(nameof(arr));
        if (arr.Length == 0) return 0;
        
        // dif = (sum of subset A) - (sum of subset B)
        long dif = 0;
        
        // There is no max heap in C#, so make the priorities negative to essentially make it a max heap.
        var items = new (long Element, long Priority)[arr.Length];
        
        for (int i = 0; i < arr.Length; i++)
        {
            items[i] = (arr[i], -(long)arr[i]);
        }
        
        var heap = new PriorityQueue<long, long>(items);
        // ccontinously remove the two greatest items and then add them back in.
        while (heap.Count > 1)
        {
            long largest = heap.Dequeue();
            long second = heap.Dequeue();

            // Placing two numbers in opposite sets leaves their difference.
            dif = largest - second;
            heap.Enqueue(dif, -dif);
        }
        // final element is our guess
        return heap.Dequeue();
    }
}