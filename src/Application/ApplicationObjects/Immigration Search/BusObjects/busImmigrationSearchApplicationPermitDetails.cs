using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationPermitDetails : busBase
    {
        public busImmigrationSearchApplicationPermitDetails()
        {
            idoBase = new cdoImmigrationSearchApplicationPermitDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationPermitDetails idoBase { get; set; }
    }
}
