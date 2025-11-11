using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicantLoosePossessionOfCertificateDetails : busBase
    {
        public busCitizenshipApplicantLoosePossessionOfCertificateDetails()
        {
            idoBase = new cdoCitizenshipApplicantLoosePossessionOfCertificateDetails();
        }

        [DataMember]
        public cdoCitizenshipApplicantLoosePossessionOfCertificateDetails idoBase {  get; set; }
    }
}
