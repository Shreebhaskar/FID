using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using ApplicationObjects;
using AdminUtility;
using ApplicationUtility;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDetail : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetail(busStudyPermitApplicationPrimaryApplicantDetail abusStudyPermitApplicationPrimaryApplicantDetail) : base(abusStudyPermitApplicationPrimaryApplicantDetail)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetail = abusStudyPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetail.idoBase);
        }



        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetail ibusStudyPermitApplicationPrimaryApplicantDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetUserInfo();
            ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.old_value = string.Empty;
            ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }

        public void SaveStudyPermitPrimaryApplicantDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetail != null && ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidateStudyPermitPrimaryApplicantDetailSave();
                    if (ibusStudyPermitApplicationPrimaryApplicantDetail.errorMsgList == null || ibusStudyPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.modified_by);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void ValidateStudyPermitPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusStudyPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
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

