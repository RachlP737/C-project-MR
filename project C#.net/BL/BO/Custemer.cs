using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Custemer
    {
        public int CustemerId;
        public string CustemerName;
        public string? Adress;
        public string? phone;

        public Custemer(int CustemerId, string CustemerName, string? Adress, string? phone)
        {
            this.CustemerId = CustemerId;
            this.CustemerName = CustemerName;
            this.Adress = Adress;
            this.phone = phone;
        }
    }
}
