using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationApplicantOtherCurrentPassport : busBase
    {
        public busImmigrationSearchApplicationApplicantOtherCurrentPassport()
        {
            idoBase = new cdoImmigrationSearchApplicationApplicantOtherCurrentPassport();
        }

        [DataMember]

        public cdoImmigrationSearchApplicationApplicantOtherCurrentPassport idoBase { get; set; }
    }
}
