using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicantLoosePossessionOfCertificateDetails
    {
        public void GetBus(entCitizenshipApplicantLoosePossessionOfCertificateDetails aentCitizenshipApplicantLoosePossessionOfCertificateDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicantLoosePossessionOfCertificateDetails, this.idoBase);
        }

        public entCitizenshipApplicantLoosePossessionOfCertificateDetails GetProto()
        {
            entCitizenshipApplicantLoosePossessionOfCertificateDetails lentCitizenshipApplicantLoosePossessionOfCertificateDetails = new entCitizenshipApplicantLoosePossessionOfCertificateDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicantLoosePossessionOfCertificateDetails);
            CommonMapper.SetMessages(this, lentCitizenshipApplicantLoosePossessionOfCertificateDetails);

            return lentCitizenshipApplicantLoosePossessionOfCertificateDetails;
        }
    }
}
