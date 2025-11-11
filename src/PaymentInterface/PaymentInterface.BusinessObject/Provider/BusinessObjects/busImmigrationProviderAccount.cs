using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    public class busImmigrationProviderAccount : busBase
    {
        public busImmigrationProviderAccount() 
        {
            idoBase = new cdoImmigrationProviderAccount();
        }
        [DataMember]
        public cdoImmigrationProviderAccount idoBase { get; set; }
    }
}
