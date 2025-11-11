using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationParentsDetails : busBase
    {
        public busImmigrationSearchApplicationParentsDetails()
        {
            idoBase = new cdoImmigrationSearchApplicationParentsDetails();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationParentsDetails idoBase { get; set; }
    }
}
