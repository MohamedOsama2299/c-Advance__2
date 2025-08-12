    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

namespace c_Advance__2
{
    internal class GraterThan : IComparable<GraterThan>

    {
        List<int> arr = new List<int>();

        public GraterThan(List<int> numbers)
        {
            arr = numbers;
        }


        public int CompareTo(GraterThan? other)
        {
            if (other is  null)
                return 1;
            {
                int count = 0;
                for (int i = 0; i < arr.Count; i++)
                {
                    for (int j = 0; j < other.arr.Count; j++)
                    {
                        if (arr[i] > other.arr[j])
                        {
                            count++;
                            break;
                        }
                    }
                }
                return count;
            }
        }
    }
}