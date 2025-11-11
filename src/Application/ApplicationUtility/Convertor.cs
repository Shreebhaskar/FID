using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;

namespace ApplicationUtility
{
    internal static class Convertor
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
    public static class ConvertMapper
    {
        public static void Map<TSource, TDest>(this TSource source, TDest destination, bool remove_audit = true)
        {
            if (source == null)
                throw new ArgumentNullException("Source ");

            if (destination == null)
                throw new ArgumentNullException("Destination ");

            PropertyInfo[] dest_properties = typeof(TDest).GetProperties();

            foreach (PropertyInfo dest_property in dest_properties)
            {
                if (remove_audit && dest_property.Name.ToString() == "created_by" || dest_property.Name.ToString() == "created_date" || dest_property.Name.ToString() == "modified_by" ||
                    dest_property.Name.ToString() == "modified_date" || dest_property.Name.ToString() == "update_seq" || dest_property.Name.ToString() == "deleted_flag" ||
                    dest_property.Name.ToString() == "idoObjState" || dest_property.Name.ToString() == "iOldColumnValues")
                {
                    continue;
                }

                PropertyInfo source_property = ((TSource)source).GetType().GetProperty(dest_property.Name);
                if (source_property != null)
                {
                    object? obj = ConvertToTarget(source_property.PropertyType, dest_property.PropertyType, source_property.GetValue(source));
                    if (obj != null)
                    {
                        dest_property.SetValue(destination, obj);
                        continue;
                    }
                    continue;
                }
                dest_property.SetValue(destination, dest_property.GetValue(destination));
            }
        }
        public static void BucketMapper<TSource, TDest>(this TSource source, TDest destination, string[] bucketList) 
        {
            if (source == null)
                throw new ArgumentNullException("Source ");
            if (destination == null)
                throw new ArgumentNullException("Destination ");

            if (bucketList == null || bucketList.Count() <= 0)
                return;

            PropertyInfo[] dest_properties = typeof(TDest).GetProperties();
            foreach (PropertyInfo dest_property in dest_properties)
            {
                if (bucketList.Contains<string>(dest_property.Name))
                {
                    PropertyInfo source_property = ((TSource)source).GetType().GetProperty(dest_property.Name);
                    if (source_property != null)
                    {
                        object? obj = ConvertToTarget(source_property.PropertyType, dest_property.PropertyType, source_property.GetValue(source));
                        if (obj != null)
                        {
                            dest_property.SetValue(destination, obj);
                            continue;
                        }
                        continue;
                    }
                }
                dest_property.SetValue(destination, dest_property.GetValue(destination));
            }
        }
        public static object ConvertToTarget(Type src_type, Type dest_type, object? src_value)
        {
            if (src_type == null || dest_type == null || src_value == null)
                return null;

            TypeConverter converter = GetTypeConverter(src_type);

            if (converter.CanConvertTo(dest_type))
            {
                return converter.ConvertTo(src_value, dest_type);
            }

            converter = GetTypeConverter(dest_type);

            if (converter.CanConvertFrom(src_type))
            {
                return converter.ConvertFrom(src_value);
            }

            return null;
        }
        public static TypeConverter GetTypeConverter(Type type)
        {
            return TypeDescriptor.GetConverter(type);
        }

    }
    public  class doBaseExt: doBase { }
    public  class AuditColumns : doBase
    {
        public static string[] RemoveAuditColumns(string[] columns)
        {
            List<string> result = new List<string>();
            string[] removeColumns = new doBaseExt().GetType().GetProperties().Select(i => i.Name).ToArray();
            foreach (var obj in columns)
            {
                bool flag = removeColumns.Contains(obj);
                if (!flag)
                {
                    result.Add(obj);
                }
            }
            return result.ToArray();
        }
    }
}
