using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi
{
    //public interface IBl
    //{
    //    public ICustemer Custemer { get; }
    //    public IProduct product { get; }
    //    public IOrder order { get; }
    //    public ISale sale { get; }

    //}
    public interface IBl
    {
        ICustemer Custemer { get; }

        IProduct Product { get; }

        IOrder Order { get; }

        ISale Sale { get; }
    }
}


