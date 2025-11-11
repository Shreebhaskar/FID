using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails idoBase { get; set; }
    }
}
