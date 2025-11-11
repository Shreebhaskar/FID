using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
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
    public class blCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail(busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail abusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail) : base(abusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail)
        {
            ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail = abusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public void SaveCitizenshipApplicantLegalAdoptedDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail != null && ibusCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
