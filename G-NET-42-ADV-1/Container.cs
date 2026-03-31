using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_1
{
    internal class Container<T>
    {
        public Container(T value)
        {
            Value = value;
        }

        public T Value { get; set; }

        public void add(T value)
        {
            Value = value;

        }

        public T get() 
        { 
            return Value;
        }
    }
}
