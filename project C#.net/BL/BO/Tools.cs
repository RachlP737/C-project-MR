using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using DO;

namespace BO
{
    public static class Tools
    {
        //#region ToString Generic Function
        ///// <summary>
        ///// פונקציה גנרית המדפיסה את כל התכונות של אובייקט מסוים
        ///// </summary>
        //public static string ToStringProperty<T>(this T obj)
        //{
        //    if (obj == null) return "";

        //    string result = "";
        //    var properties = obj.GetType().GetProperties();

        //    foreach (var prop in properties)
        //    {
        //        var value = prop.GetValue(obj, null);

        //        // טיפול ברשימות (IEnumerable) שאינן מחרוזת
        //        if (value is System.Collections.IEnumerable list && !(value is string))
        //        {
        //            result += $"{prop.Name}: [";
        //            foreach (var item in list)
        //            {
        //                result += $"\n  {item}";
        //            }
        //            result += " ]\n";
        //        }
        //        else
        //        {
        //            result += $"{prop.Name}: {value}\n";
        //        }
        //    }
        //    return result;
        //}
        //#endregion

        //#region Customer Mappings
        //public static BO.Customer CopyToBO(this DO.Customer doCust)
        //{
        //    return new BO.Customer()
        //    {
        //        CustomerId = doCust.CustomerId,
        //        CustomerName = doCust.CustomerName,
        //        Adress = doCust.Adress,
        //        Phone = doCust.Phone
        //    };
        //}

        //public static DO.Customer CopyToDO(this BO.Customer boCust)
        //{
        //    // כאן אנחנו משתמשים בבנאי של DO.Customer
        //    // וודאי שהסדר של הפרמטרים בבנאי של ה-DO תואם לסדר כאן
        //    return new DO.Customer(
        //        boCust.CustomerId,
        //        boCust.CustomerName,
        //        boCust.Adress,
        //        boCust.Phone
        //    );
        //}
        //#endregion

        //#region Product Mappings
        //public static BO.Product CopyToBO(this DO.Product doProd)
        //{
        //    return new BO.Product()
        //    {
        //        ProductId = doProd.ProductId,
        //        ProductName = doProd.ProductName,
        //        Category = (BO.Category)doProd.Category, // המרה בין ה-Enums
        //        Price = doProd.Price,
        //        AmountProduct = doProd.AmountProduct,
        //    };
        //}

        //public static DO.Product CopyToDO(this BO.Product boProd)
        //{
        //    return new DO.Product(
        //        boProd.ProductId,
        //        boProd.ProductName,
        //        (DO.Category)boProd.Category, // המרה בין ה-Enums
        //        boProd.Price,
        //        boProd.AmountProduct
        //    );
        //}
        //#endregion

        //#region Sale Mappings
        //public static BO.Sale CopyToBO(this DO.Sale doSale)
        //{
        //    return new BO.Sale()
        //    {
        //        SaleId = doSale.SaleId,
        //        ProductID = doSale.ProductID,
        //        MinProductSale = doSale.MinProductSale,
        //        SumPriceSale = doSale.SumPriceSale,
        //        IfEveryOne = doSale.IfEveryOne,
        //        StartrSale = doSale.StartrSale,
        //        EndSale = doSale.EndSale
        //    };
        //}

        //public static DO.Sale CopyToDO(this BO.Sale boSale)
        //{
        //    return new DO.Sale(
        //        boSale.SaleId,
        //        boSale.ProductID,
        //        boSale.MinProductSale,
        //        boSale.SumPriceSale,
        //        boSale.IfEveryOne,
        //        boSale.StartrSale,
        //        boSale.EndSale
        //    );
        //}
        //#endregion
    }
}