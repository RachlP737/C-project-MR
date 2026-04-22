//using BlApi;
//using BO;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Reflection;
//using Tools;
//using DalApi;





//namespace BlImplementation
//{
//    internal class CustemerImplementation : ICustemer
//    {
//        // גישה לשכבת הנתונים
//        private DalApi.IDal _dal = DalApi.Factory.Get;

//        public int Create(BO.Custemer item)
//        //public int Create(BO.Custemer boCust)
//        {

//            BO.Custemer? dalCustemer = _dal.Custemer.Read(item.CustemerId);

//            if (dalCustemer != null)
//            {
//                LogManager.WriteToLog("Custemer already exists", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
//                throw new Exception($"Custemer with ID {item.CustemerId} already exists.");
//            }

//            // 2. המרה מ-BO (אובייקט לוגי) ל-DO (אובייקט נתונים)
//            BO.Custemer newDoCustemer = new BO.Custemer
//            {
//                CustemerId = item.CustemerId,
//                CustemerName = item.CustemerName,
//                Adress = item.Adress,
//                phone = item.phone
//            };

//            // 3. שליחה ל-DAL ליצירה והחזרת ה-ID
//            int id = _dal.Custemer.Create(newDoCustemer);

//            LogManager.WriteToLog("Created Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
//            return id;
//        }

//        public BO.Custemer? Read(int id)
//        {
//            LogManager.WriteToLog("Read Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);

//            // קריאה מה-DAL
//            BO.Custemer? doCust = _dal.Custemer.Read(id);

//            // אם לא נמצא - החזר null, אם נמצא - המר ל-BO
//            return doCust == null ? null : new BO.Custemer(doCust.CustemerId, doCust.CustemerName, doCust.Adress, doCust.phone);
//        }

//        public BO.Custemer? Read(Func<BO.Custemer, bool> filter)
//        {
//            // שליפת כל הלקוחות, המרה ל-BO והפעלת הפילטר
//            return ReadAll().FirstOrDefault(filter);
//        }

//        public List<BO.Custemer> ReadAll(Func<BO.Custemer, bool>? filter = null)
//        {
//            LogManager.WriteToLog("ReadAll Custemers", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);

//            // 1. קבלת כל הנתונים מה-DAL
//            // 2. המרה מרשימת DO לרשימת BO
//            var allBoCustemers = from BO.Custemer doCust in _dal.Custemer.ReadAll()
//                                 select new BO.Custemer(doCust.CustemerId, doCust.CustemerName, doCust.Adress, doCust.phone);

//            // 3. הפעלת פילטר אם קיים
//            if (filter != null)
//            {
//                return allBoCustemers.Where(filter).ToList();
//            }

//            return allBoCustemers.ToList();
//        }

//        public void Update(BO.Custemer item)
//        {
//            // בדיקה אם הלקוח קיים לפני עדכון
//            if (_dal.Custemer.Read(item.CustemerId) == null)
//            {
//                throw new Exception("Custemer does not exist");
//            }

//            // המרה ל-DO ועדכון
//            BO.Custemer doCust = new BO.Custemer
//            {
//                CustemerId = item.CustemerId,
//                CustemerName = item.CustemerName,
//                Adress = item.Adress,
//                phone = item.phone
//            };

//            _dal.Custemer.Update(doCust);
//            LogManager.WriteToLog("Updated Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
//        }

//        public void Delete(int id)
//        {
//            // בדרך כלל ב-BL בודקים אם מותר למחוק (למשל אם אין לו הזמנות פעילות)
//            try
//            {
//                _dal.Custemer.Delete(id);
//                LogManager.WriteToLog("Deleted Custemer", MethodBase.GetCurrentMethod().DeclaringType.FullName, MethodBase.GetCurrentMethod().Name);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception("Could not delete Custemer", ex);
//            }
//        }
//    }
//}



using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using Tools; // חשוב כדי שה-CopyTo יעבוד
using DalApi;

namespace BlImplementation
{
    internal class CustemerImplementation : ICustemer
    {
        private readonly IDal _dal = Factory.Get;

        public int Create(BO.Custemer boCustemer)
        {
            try
            {
                // כאן הקסם: הלוגיקה קצרה כי ה-Tools עושה את העבודה
                return _dal.Custemer.Create(boCustemer.CopyToDO());
            }
            catch (BO.BlAlreadyExistsException ex)
            {
                throw new BO.BlAlreadyExistsException($"Custemer with ID {boCustemer.CustemerId} already exists", ex);
            }
        }

        public BO.Custemer? Read(int id)
        {
            try
            {
                var doCust = _dal.Custemer.Read(id);
                if (doCust == null)
                    throw new BO.BlDoesNotExistException($"Custemer {id} not found");

                return doCust.CopyToBO();
            }
            catch (BO.BlDoesNotExistException ex)
            {
                throw new BO.BlDoesNotExistException($"Custemer {id} not found", ex);
            }
        }

        // שאר הפונקציות (ReadAll, Update, Delete) צריכות להשתמש באותו סגנון קצר
    }
}