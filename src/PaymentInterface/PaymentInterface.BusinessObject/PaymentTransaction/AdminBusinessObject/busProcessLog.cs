using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class busProcessLog
    {
        public busProcessLog()
        {
            idoBase = new cdoProcessLog();
        }
        [DataMember]
        public cdoProcessLog idoBase { get; set; }
    }
}
