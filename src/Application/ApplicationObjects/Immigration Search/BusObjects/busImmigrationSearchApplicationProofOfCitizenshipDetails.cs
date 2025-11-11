using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationProofOfCitizenshipDetails : busBase
    {
        public busImmigrationSearchApplicationProofOfCitizenshipDetails()
        {
            idoBase = new cdoImmigrationSearchApplicationProofOfCitizenshipDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationProofOfCitizenshipDetails idoBase { get; set; }
    }
}
