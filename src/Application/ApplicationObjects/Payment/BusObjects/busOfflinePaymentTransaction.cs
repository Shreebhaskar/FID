using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busOfflinePaymentTransaction : busBase
    {
        public busOfflinePaymentTransaction() 
        {
            idoBase = new cdoOfflinePaymentTransaction();
            pentDocumentFile = new entDocumentFile();
        }

        [DataMember]
        public cdoOfflinePaymentTransaction idoBase { get; set; }

       [DataMember]
       public entDocumentFile pentDocumentFile { get; set; }

        [DataMember]
        public busReceipt ibusReceipt { get; set; }

    }
}
