using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    public class blInvestorPermitApplicationPrimaryApplicantDetail : blBase
    {
        public busInvestorPermitApplicationPrimaryApplicantDetail ibusInvestorPermitApplicationPrimaryApplicantDetail { get; set; }
        public blInvestorPermitApplicationPrimaryApplicantDetail(busInvestorPermitApplicationPrimaryApplicantDetail abusInvestorPermitApplicationPrimaryApplicantDetail) : base(abusInvestorPermitApplicationPrimaryApplicantDetail)
        {
            ibusInvestorPermitApplicationPrimaryApplicantDetail = abusInvestorPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.old_value =string.Empty;
            ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.old_value = JsonUtility.SerializeObject(ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase);
            return base.BeforeSave();
        }
        internal void SaveInvestorPermitApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveInvestorPermitPrimaryApplicantDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    //ValidateWorkPermitPrimaryApplicantDetailSave();
                    if (ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList == null || ibusInvestorPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.modified_by);
                    }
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
