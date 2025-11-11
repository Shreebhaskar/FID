using Galaxy.BaseObjects;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji : busBase
    {
        public busVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji()
        {
            idoBase = new cdoVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji();
            icontact_person_residential_address = new entAddress();
        }

        [DataMember]
        public cdoVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji idoBase { get; set; }

        [DataMember]
        public entAddress icontact_person_residential_address { get; set; }

    }
}
