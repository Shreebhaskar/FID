using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface
{
    public class Convertor
    {
        public static List<T> GetList<T>(DataTable dataTable, doState doState = doState.Selected)
        {
            List<T> list = new List<T>();
            try
            {
                Type typefromhandle = typeof(T);
                string text = typefromhandle.ToString().Split(".").Last();
                if (dataTable != null && dataTable.Rows != null && dataTable.Rows.Count > 0)
                {
                    bool flag = text.StartsWith("bus");
                    bool flag1 = text.StartsWith("cdo") || text.StartsWith("do");
                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (flag)
                        {
                            T val = Activator.CreateInstance<T>();
                            list.Add(val);
                            SetcdoType(val, row, doState);
                        }
                        else if (flag1)
                        {
                            object classInstance = GetClassInstance(typefromhandle, row, doState);
                            list.Add((T)classInstance);
                            dlBase obj = new dlBase(classInstance as doBase);
                            obj.UpdateConfigValueDescription();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return list;
        }
        private static void SetcdoType(object val, DataRow row, doState doState)
        {
            PropertyInfo[] propertyInfo = val.GetType().GetProperties();
            if (propertyInfo != null && propertyInfo.Length > 0)
            {
                foreach (PropertyInfo property in propertyInfo)
                {
                    if (property.Name == "idoBase")
                    {
                        object classInstance = GetClassInstance(property.PropertyType, row, doState);
                        property.SetValue(val, classInstance);
                        dlBase obj2 = new dlBase(classInstance as doBase);
                        obj2.UpdateConfigValueDescription();
                        break;
                    }

                }
            }
        }

        public static object GetClassInstance(Type T, DataRow row, doState doState)
        {
            object obj = Activator.CreateInstance(T);
            PropertyInfo[] properties = T.GetProperties();
            if (properties != null && properties.Length > 0)
            {
                foreach (PropertyInfo propertyInfo in properties)
                {
                    DataColumnCollection dataRowCollection = row.Table.Columns;
                    if (dataRowCollection.Contains(propertyInfo.Name))
                    {
                        if (row[propertyInfo.Name] != null && !DBNull.Value.Equals(row[propertyInfo.Name]))
                        {
                            propertyInfo.SetValue(obj, row[propertyInfo.Name]);
                        }
                    }
                    else
                    {
                        object obj1 = propertyInfo.GetValue(obj);
                        propertyInfo.SetValue(obj, obj1);
                    }
                    if (propertyInfo.Name == "idoObjState")
                    {
                        propertyInfo.SetValue(obj, doState);
                    }
                }
            }
            return obj;
        }
    }
}
