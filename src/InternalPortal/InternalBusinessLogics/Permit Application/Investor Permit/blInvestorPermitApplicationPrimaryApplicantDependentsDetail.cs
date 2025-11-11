using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public  class blInvestorPermitApplicationPrimaryApplicantDependentsDetail : blBase
    {

        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantDependentsDetail ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail { get; set; }

        public blInvestorPermitApplicationPrimaryApplicantDependentsDetail(busInvestorPermitApplicationPrimaryApplicantDependentsDetail abusInvestorPermitApplicationPrimaryApplicantDependentsDetail):
            base(abusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail = abusInvestorPermitApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase);
        }

        internal void SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null && ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && (ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null || ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0))
                {
                    Save();
                    ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.last_edited_by_full_name =
                        AdminWrapper.GetUserFullNameByUserLoginId(ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.modified_by);
                    DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal,
                        new string[] { "@SOURCE_PRIMARY_ID", "@APPLICANT_TYPE_VALUE", "@PERMIT_CATEGORY_VALUE", "@IS_QUALIFIED", "@USER_LOGIN_ID" },
                        new object[] { ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.investor_permit_application_primary_applicant_dependents_detail_id, PermitApplicationConstants.PermitApplication.document_for_dependent_value, PermitApplicationConstants.PermitApplication.Investor_permit_category, ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.idoBase.is_qualified, ibusInvestorPermitApplicationPrimaryApplicantDependentsDetail.userInfo.userLoginID });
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
