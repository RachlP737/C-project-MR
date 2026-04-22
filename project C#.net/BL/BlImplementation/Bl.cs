using BlApi;
using BlImplementation;
using BlImplementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation
{
    internal class Bl : IBl
    {

        public IProduct Product => new ProductImplementation();
        public ICustemer Custemer => new CustemerImplementation();
        public ISale Sale => new SaleImplementation();
        public IOrder Order => new OrderImplementation();

    }
}




