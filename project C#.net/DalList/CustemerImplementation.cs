using DalApi;
using Do;
using System.Reflection;
using Tools;

namespace Dal
{
    internal class CustemerImplementation : ICustemer
    {


        public int Create(Custemer item)
        {
            var custemerToRemove = DataSource.Custemers.FirstOrDefault(c => item.CustemerId == c.CustemerId);
            if (custemerToRemove != null) 
            {
                LogManager.WriteToLog("create Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
                throw new DalAlreadyExistsException("An object of type Custemer with such an ID already exists.");
            }
            //foreach (var Custemer in DataSource.Custemers)
            //{
            //    if (item.CustemerId == Custemer?.CustemerId)
            //    {
            //        throw new DalAlreadyExistsException("An object of type Custemer with such an ID already exists.");
            //    }
            //}

            DataSource.Custemers.Add(item);
            LogManager.WriteToLog("create Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
            return item.CustemerId;
        }

        public void Delete(int id)
        {
            LogManager.WriteToLog("Cannot delete this object", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);

            throw new DalAlreadyExistsException("Cannot delete this object");
        }
        public Custemer? Read(Func<Custemer, bool> filter)
        {
            if (DataSource.Custemers == null) return null;
            LogManager.WriteToLog("Read Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);

            return DataSource.Custemers.FirstOrDefault(filter);
        }
        public Custemer? Read(int id)
        {
            LogManager.WriteToLog("Read Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);

            return DataSource.Custemers.FirstOrDefault(c => c != null && c.CustemerId == id);
            //throw new DalDoesNotExistException("An object of type Custemer with such an ID does not exist.");
        }






        public List<Custemer> ReadAll(Func<Custemer, bool>? filter = null)
        {
           if (filter == null)
            {
                LogManager.WriteToLog("ReadAll Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
                return DataSource.Custemers.Select(c => c).ToList();
            }
            LogManager.WriteToLog("ReadAll Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
            return DataSource.Custemers.Where(c => c != null && filter(c)).ToList();
        }


        public void Update(Custemer item)
        {
           // Custemer existingCustemer = null;
            var existingCustemer = DataSource.Custemers.FirstOrDefault(c => item.CustemerId == c.CustemerId);

            if (existingCustemer != null)
            {
                DataSource.Custemers.Remove(existingCustemer);
                DataSource.Custemers.Add(item);
            }
            else
            {
                LogManager.WriteToLog("Update Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
                throw new DalDoesNotExistException("An object of type Custemer with such an ID does not exist.");
            }
        }
    }
}
