using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchFees : busBase
    {
        public busImmigrationSearchFees()
        {
            idoBase = new cdoImmigrationSearchFees();
        }

        [DataMember]
        public cdoImmigrationSearchFees idoBase { get; set; }
    }
}
