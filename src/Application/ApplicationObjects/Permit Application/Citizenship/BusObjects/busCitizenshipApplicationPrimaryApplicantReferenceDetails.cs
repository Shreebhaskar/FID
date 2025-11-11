using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantReferenceDetails : busBase
    {
        public busCitizenshipApplicationPrimaryApplicantReferenceDetails()
        {
            idoBase = new  cdoCitizenshipApplicationPrimaryApplicantReferenceDetails();
            ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
        }

        [DataMember]

        public cdoCitizenshipApplicationPrimaryApplicantReferenceDetails idoBase { get; set; }


        [DataMember]
        public List<busCitizenshipApplicationDocuments> ilstbusCitizenshipApplicationDocuments { get; set; }
    }
}
