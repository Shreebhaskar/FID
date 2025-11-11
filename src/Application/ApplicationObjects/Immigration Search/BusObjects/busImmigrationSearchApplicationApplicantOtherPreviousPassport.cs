using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationApplicantOtherPreviousPassport : busBase
    {
        public busImmigrationSearchApplicationApplicantOtherPreviousPassport()
        {
            idoBase = new cdoImmigrationSearchApplicationApplicantOtherPreviousPassport();
        }

        [DataMember]
        public cdoImmigrationSearchApplicationApplicantOtherPreviousPassport idoBase { get; set; }
    }
}
