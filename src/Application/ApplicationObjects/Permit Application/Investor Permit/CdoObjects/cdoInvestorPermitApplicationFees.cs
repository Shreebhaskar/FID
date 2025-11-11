using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;

using System.Threading.Tasks;
using ApplicationObjects;

namespace ApplicationObjects
{
[DataContract]
[Serializable]
public class cdoInvestorPermitApplicationFees : doInvestorPermitApplicationFees
{
        public cdoInvestorPermitApplicationFees()
        {

        }

        [DataMember]
        public string Fee_Type { get; set; }

        [DataMember]
        public string Mandatory { get; set; }
    }
}
