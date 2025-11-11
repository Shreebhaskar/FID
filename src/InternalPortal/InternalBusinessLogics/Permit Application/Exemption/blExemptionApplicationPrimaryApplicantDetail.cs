using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace InternalBusinessLogics
{

    public class blExemptionApplicationPrimaryApplicantDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantDetail ibusExemptionApplicationPrimaryApplicantDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantDetail(busExemptionApplicationPrimaryApplicantDetail abusExemptionApplicationPrimaryApplicantDetail) : base(abusExemptionApplicationPrimaryApplicantDetail)
        {
            ibusExemptionApplicationPrimaryApplicantDetail = abusExemptionApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusExemptionApplicationPrimaryApplicantDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SaveExemptionPrimaryApplicantDetail()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDetail != null && ibusExemptionApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidateExemptionPrimaryApplicantDetailSave();
                    if (ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList == null || ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusExemptionApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusExemptionApplicationPrimaryApplicantDetail.idoBase.modified_by);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateExemptionPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusExemptionApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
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
