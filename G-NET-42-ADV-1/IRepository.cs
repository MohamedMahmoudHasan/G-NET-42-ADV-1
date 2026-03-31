using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_1
{
    internal interface IRepository<T>
    {
        T GetById(int id);
        List<T> GetAll();

        void add(T value);



    }
}
