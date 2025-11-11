using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessLogics
{
    internal static class NullChecker
    {
        public static T IfNullReturnNew<T>(this T obj) where T : class, new()
        {
            return obj ?? new T();
        }

    }
}
