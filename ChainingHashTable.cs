namespace ConsoleAppDPSA_LR2
{
    public class ChainingHashTable
    {
        private List<int>[] buckets;
        private int capacity;
        private int count;

        public ChainingHashTable(List<int> elements)
        {
           
            if (elements == null)
                throw new ArgumentNullException(nameof(elements));

            this.capacity = Convert.ToInt32(elements.Count * 0.3);
            buckets = new List<int>[capacity];

            for (int i = 0; i < capacity; i++)
            {
                buckets[i] = new List<int>();
            }

            elements.ForEach(x => Add(x));
        }
        private int GetHash(int key)
        {
            return Math.Abs(key % capacity);
        }
        public bool Add(int key)
        {
            int index =  GetHash(key);
            var chain = buckets[index];

            if (chain.Contains(key))
            {
                return false; 
            }

            chain.Add(key);
            count++;
            return true;
        }

        public int GetElementIndex(int key)
        {
            int bucketIndex = GetHash(key);
            var chain = buckets[bucketIndex];

            for (int i = 0; i < chain.Count; i++)
            {
                if (chain[i] == key)
                {
                    return i; 
                }
            }

            return -1;
        }
        public int GetBucketIndex(int key)
        {
            return GetHash(key);
        }
        public bool Remove(int key)
        {
            int index = GetHash(key);
            var chain = buckets[index];

            bool removed = chain.Remove(key);
            if (removed)
            {
                count--;
            }
            return removed;
        }
    }
}
