using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{

    public partial class busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails : busBase
    {
        public busResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails()
        {
            idoBase = new cdoResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails();

        }

        [DataMember]
        public cdoResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails idoBase { get; set; }
    }
}
