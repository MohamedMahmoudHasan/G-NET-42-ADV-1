using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_1
{
    internal class SafeList<T>
    {
        private readonly List<T> _list;

        public T GetValue(int index) 
        {
            if (index>=0 && index<_list.Count)
            {
                return _list[index];
            }

            return default;
        }
    }
}
