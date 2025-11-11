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
    public partial class busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji()
        {
            idoBase = new cdoCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            ientResidentialAddress = new entAddress();
        }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji idoBase {  get; set; }

        [DataMember]
        public entAddress ientResidentialAddress { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationDocuments> ilstbusCitizenshipApplicationDocuments { get; set; }
    }
}
