using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{

    public class blInvestorPermitApplicationPrimaryApplicantDetail : blBase
    {
        public busInvestorPermitApplicationPrimaryApplicantDetail ibusInvestorPermitApplicationPrimaryApplicantDetail { get; set; }
        public blInvestorPermitApplicationPrimaryApplicantDetail(busInvestorPermitApplicationPrimaryApplicantDetail abusInvestorPermitApplicationPrimaryApplicantDetail) : base(abusInvestorPermitApplicationPrimaryApplicantDetail)
        {
            ibusInvestorPermitApplicationPrimaryApplicantDetail = abusInvestorPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase);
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
                        DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal,
                            new string[] { "@SOURCE_PRIMARY_ID", "@APPLICANT_TYPE_VALUE", "@PERMIT_CATEGORY_VALUE", "@IS_QUALIFIED", "@USER_LOGIN_ID" },
                            new object[] { ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.investor_permit_application_primary_applicant_detail_id, PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value, PermitApplicationConstants.PermitApplication.Investor_permit_category, MasterConstants.YesConst, ibusInvestorPermitApplicationPrimaryApplicantDetail.userInfo.userLoginID });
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
