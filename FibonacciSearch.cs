namespace ConsoleAppDPSA_LR2
{
    public class FibonacciSearch
    {
        private List<int> _list;
        public FibonacciSearch(IEnumerable<int> collection)
        {
            _list = collection.ToList();
        }
        public void Add(int value)
        {
            if (_list.Count == 0)
            {
                _list.Add(value);
                return;
            }

            int insertIndex = FindInsertPosition(value);
            _list.Insert(insertIndex, value);
        }

        private int FindInsertPosition(int value)
        {
            int fibM2 = 0;
            int fibM1 = 1;
            int fibM = fibM2 + fibM1;

            while (fibM < _list.Count)
            {
                fibM2 = fibM1;
                fibM1 = fibM;
                fibM = fibM2 + fibM1;
            }

            int offset = -1;

            while (fibM > 1)
            {
                int i = Math.Min(offset + fibM2, _list.Count - 1);

                if (_list[i] < value)
                {
                    offset = i;
                    fibM = fibM1;
                    fibM1 = fibM2;
                    fibM2 = fibM - fibM1;
                }
                else if (_list[i] > value)
                {
                    fibM = fibM2;
                    fibM1 = fibM1 - fibM2;
                    fibM2 = fibM - fibM1;
                }
                else
                {
                    return i + 1;
                }
            }

            if (offset + 1 < _list.Count && _list[offset + 1] < value)
            {
                return offset + 2;
            }

            return offset + 1;
        }

        public int Search(int value)
        {
            if (_list.Count == 0)
                return -1;


            int fibM2 = 0;
            int fibM1 = 1;
            int fibM = fibM2 + fibM1;


            while (fibM < _list.Count)
            {
                fibM2 = fibM1;
                fibM1 = fibM;
                fibM = fibM2 + fibM1;
            }

            int offset = -1;
            int i = 0;

            while (fibM > 1)
            {

                i = Math.Min(offset + fibM2, _list.Count - 1);

                if (_list[i] < value)
                {
                    fibM = fibM1;
                    fibM1 = fibM2;
                    fibM2 = fibM - fibM1;
                    offset = i;
                }
                else if (_list[i] > value)
                {
                    fibM = fibM2;
                    fibM1 = fibM1 - fibM2;
                    fibM2 = fibM - fibM1;
                }
                else
                {
                    return i;
                }
            }

            if (fibM1 == 1 && offset + 1 < _list.Count && _list[offset + 1] == value)
            {
                return offset + 1;
            }

            return -1;
        }

        public bool Remove(int value)
        {
            int index = Search(value);
            if (index >= 0)
            {
                _list.RemoveAt(index);
                return true;
            }
            return false;
        }
    }
}
