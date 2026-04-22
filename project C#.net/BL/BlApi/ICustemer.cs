//using Do; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using BO;

namespace BlApi
{
    public interface ICustemer
    {
        int Create(BO.Custemer item);
        BO.Custemer? Read(int id);
        BO.Custemer? Read(Func<BO.Custemer, bool>? filter = null);
        List<BO.Custemer?> ReadAll(Func<BO.Custemer, bool>? filter = null);
        void Update(BO.Custemer item);
        void Delete(int id);
        bool IsExist(int id);
    }
}

