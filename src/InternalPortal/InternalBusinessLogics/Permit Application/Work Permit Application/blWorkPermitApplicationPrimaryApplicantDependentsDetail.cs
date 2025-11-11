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
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPrimaryApplicantDependentsDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantDependentsDetail(busWorkPermitApplicationPrimaryApplicantDependentsDetail abusWorkPermitApplicationPrimaryApplicantDependentsDetail) : base(abusWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantDependentsDetail = abusWorkPermitApplicationPrimaryApplicantDependentsDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantDependentsDetail ibusWorkPermitApplicationPrimaryApplicantDependentsDetail { get; private set; }

        internal void SaveWorkPermitApplicationPrimaryApplicantDependentsDetail()
        {
            ValidateWorkPermitApplicationPrimaryApplicantDependentsDetailSave();
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail != null && ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase != null && (ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList == null || ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.errorMsgList.Count == 0))
                {
                    Save();
                    ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.last_edited_by_full_name =
                        AdminWrapper.GetUserFullNameByUserLoginId(ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.modified_by);

                    DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal,
                        new string[] { "@SOURCE_PRIMARY_ID", "@APPLICANT_TYPE_VALUE", "@PERMIT_CATEGORY_VALUE", "@IS_QUALIFIED", "@USER_LOGIN_ID" },
                        new object[] { ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.work_permit_application_primary_applicant_dependents_detail_id, PermitApplicationConstants.PermitApplication.document_for_dependent_value, PermitApplicationConstants.PermitApplication.work_permit_category, ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.idoBase.is_qualified, ibusWorkPermitApplicationPrimaryApplicantDependentsDetail.userInfo.userLoginID });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateWorkPermitApplicationPrimaryApplicantDependentsDetailSave()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
