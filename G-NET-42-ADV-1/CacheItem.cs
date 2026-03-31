using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_1
{
    internal class CacheItem<T>
    {
        public T Value { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
