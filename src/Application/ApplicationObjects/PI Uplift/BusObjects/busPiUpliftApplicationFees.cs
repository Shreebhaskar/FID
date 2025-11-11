using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busPiUpliftApplicationFees : busBase
    {
        public busPiUpliftApplicationFees()
        {
            idoBase = new cdoPiUpliftApplicationFees();
        }
        [DataMember]

        public cdoPiUpliftApplicationFees idoBase { get; set; }
    }
}
