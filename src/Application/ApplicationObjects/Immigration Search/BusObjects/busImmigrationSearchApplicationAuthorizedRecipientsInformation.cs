using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationAuthorizedRecipientsInformation : busBase
    {
        public busImmigrationSearchApplicationAuthorizedRecipientsInformation()
        {
            idoBase = new cdoImmigrationSearchApplicationAuthorizedRecipientsInformation();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationAuthorizedRecipientsInformation idoBase { get; set; }
    }
}
