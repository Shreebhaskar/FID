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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantPositionDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantPositionDetail(busWorkPermitApplicationPrimaryApplicantPositionDetail abusWorkPermitApplicationPrimaryApplicantPositionDetail) : base(abusWorkPermitApplicationPrimaryApplicantPositionDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantPositionDetail = abusWorkPermitApplicationPrimaryApplicantPositionDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantPositionDetail ibusWorkPermitApplicationPrimaryApplicantPositionDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase.old_value =string.Empty;
           ibusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusWorkPermitApplicationPrimaryApplicantPositionDetail.idoBase);
            return base.BeforeSave();
        }

        internal virtual void SaveWorkPermitApplicationPrimaryApplicantPositionDetail()
        {
            try
            {
                Save();
            }
            catch(Exception ex) 
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
    }
}
