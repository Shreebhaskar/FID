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
    public class blWorkPermitApplicationPrimaryApplicantDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantDetail(busWorkPermitApplicationPrimaryApplicantDetail abusWorkPermitApplicationPrimaryApplicantDetail) : base(abusWorkPermitApplicationPrimaryApplicantDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantDetail = abusWorkPermitApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantDetail ibusWorkPermitApplicationPrimaryApplicantDetail { get; private set; }

        public void SaveWorkPermitPrimaryApplicantDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDetail != null && ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidateWorkPermitPrimaryApplicantDetailSave();
                    if (ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null || ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.modified_by);
                        DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_UpdatePermitTableWhenPermitDetailsEditedinInternal,
                            new string[] { "@SOURCE_PRIMARY_ID", "@APPLICANT_TYPE_VALUE", "@PERMIT_CATEGORY_VALUE", "@IS_QUALIFIED", "@USER_LOGIN_ID" },
                            new object[] { ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id, PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value, PermitApplicationConstants.PermitApplication.work_permit_category, MasterConstants.YesConst, ibusWorkPermitApplicationPrimaryApplicantDetail.userInfo.userLoginID});
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateWorkPermitPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusWorkPermitApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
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
