using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationFees : busBase
    {
        public busCitizenshipApplicationFees()
        {
            idoBase = new cdoCitizenshipApplicationFees();
        }

        [DataMember]

        public cdoCitizenshipApplicationFees idoBase { get; set; }
    }
}
