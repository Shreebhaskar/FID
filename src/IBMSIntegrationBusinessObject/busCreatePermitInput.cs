
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace IBMSIntegrationBusinessObject
{
    public  class busCreatePermitInput : busBase
    {

        [DataMember]
        public DateTime? dateOfBirth { get; set; }
        [DataMember]
        public DateTime? endDate { get; set; }
        [DataMember]
        public string firstName { get; set; }
        [DataMember]
        public string gender { get; set; }

        [DataMember]
        public string lastName { get; set; }

        [DataMember]
        public string locationCode { get; set; }
        [DataMember]
        public string nationality { get; set; }
        [DataMember]
        public DateTime? passportExpiryDate { get; set; }
        [DataMember]
        public string passportNo { get; set; }

        [DataMember]
        public string permitCategory { get; set; }

        [DataMember]
        public string permitType { get; set; }
        [DataMember]
        public DateTime? startDate { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public string transactionType { get; set; }
    }
}
