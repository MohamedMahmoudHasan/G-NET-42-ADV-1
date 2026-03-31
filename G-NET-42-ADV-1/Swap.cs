using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_1
{
    internal class Swap
    {
        public static void SwapElement<T>(ref T first, ref T second)
        {

            T temp = first;
            first = second;
            second = temp;

        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {

            T max = items[0];

            foreach (T item in items)
            {
                if (item.CompareTo(max) > 0)
                {
                    max = item;
                }

            }

            return max;

        }


    }
}
