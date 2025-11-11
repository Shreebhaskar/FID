using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoCitizenshipApplicantLoosePossessionOfCertificateDetails : doCitizenshipApplicantLoosePossessionOfCertificateDetails
    {
        public cdoCitizenshipApplicantLoosePossessionOfCertificateDetails()
        {
            type_of_certificate_loose_id = 4079;
        }


        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_certificate_loose_description { get; set; }
    }
}
