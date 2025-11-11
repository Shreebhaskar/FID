using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicantLoosePossessionOfCertificateDetails : blBase
    {
        public blCitizenshipApplicantLoosePossessionOfCertificateDetails(busCitizenshipApplicantLoosePossessionOfCertificateDetails abusCitizenshipApplicantLoosePossessionOfCertificateDetails) : base(abusCitizenshipApplicantLoosePossessionOfCertificateDetails)
        {
            ibusCitizenshipApplicantLoosePossessionOfCertificateDetails = abusCitizenshipApplicantLoosePossessionOfCertificateDetails;
            iDLBase = new dlBase(abusCitizenshipApplicantLoosePossessionOfCertificateDetails.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicantLoosePossessionOfCertificateDetails ibusCitizenshipApplicantLoosePossessionOfCertificateDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenApplicantLoosePossessionOfCertificateDetails()
        {
            try
            {
                if (ibusCitizenshipApplicantLoosePossessionOfCertificateDetails != null && ibusCitizenshipApplicantLoosePossessionOfCertificateDetails.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                Galaxy.Common.ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
