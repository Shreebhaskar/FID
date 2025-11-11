using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics.Extension
{
    internal static class dlBaseExt
    {
        public static List<T> Select<T>(string fieldName = "", string operatorType = "", object value = null)
        {
            if (value is null)
                value = "";

            return dlBase.Select<T>(new string[] { fieldName },
                   new string[] { operatorType }, new object[] { value }).ToList();
        }
    }
}
