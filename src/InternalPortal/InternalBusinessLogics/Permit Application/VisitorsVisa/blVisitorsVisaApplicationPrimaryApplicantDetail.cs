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
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplicationPrimaryApplicantDetail : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantDetail(busVisitorsVisaApplicationPrimaryApplicantDetail abusVisitorsVisaApplicationPrimaryApplicantDetail) : base(abusVisitorsVisaApplicationPrimaryApplicantDetail)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantDetail = abusVisitorsVisaApplicationPrimaryApplicantDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantDetail ibusVisitorsVisaApplicationPrimaryApplicantDetail { get; private set; }



        public override busBase BeforeSave()
        {
          //  ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveVisitorsVisaApplicationPrimaryApplicantDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null)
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

        public void SaveVisitorsVisaPrimaryApplicantDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase != null)
                {
                    ValidateVisitorsVisaPrimaryApplicantDetailSave();
                    if (ibusVisitorsVisaApplicationPrimaryApplicantDetail.errorMsgList == null || ibusVisitorsVisaApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.last_edited_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.modified_by);

                        if(ibusVisitorsVisaApplicationPrimaryApplicantDetail.errorMsgList == null || ibusVisitorsVisaApplicationPrimaryApplicantDetail.errorMsgList.Count == 0)
                        {
                            UpdatePermitAfterApplicationDetailsChange();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateVisitorsVisaPrimaryApplicantDetailSave()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantDetail.errorMsgList == null)
                {
                    ibusVisitorsVisaApplicationPrimaryApplicantDetail.errorMsgList = new List<uMessage>();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void UpdatePermitAfterApplicationDetailsChange()
        {
            busPermit lbusPermit = new busPermit();
            try
            {
                string query = "SELECT APT.* FROM\r\nAPP_PERMIT_APPLICATION APA WITH(NOLOCK) \r\nLEFT JOIN APP_VISITORS_VISA_APPLICATION AVP WITH(NOLOCK)  ON AVP.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID \r\nLEFT JOIN APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL  AVG WITH(NOLOCK) \r\nON AVG.VISITORS_VISA_APPLICATION_ID = AVP.VISITORS_VISA_APPLICATION_ID \r\nleft join APP_PERMIT APT with(nolock) ON APT.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID \r\nWHERE AVG.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID=@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID";

                  lbusPermit = dlBase.Select<busPermit>(query, new string[] { "@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new object[] { ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id }).LastOrDefault();

                if(lbusPermit != null && lbusPermit.idoBase != null)
                {
                    lbusPermit.idoBase.first_name = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.given_names;
                    lbusPermit.idoBase.last_name = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.surname;
                    lbusPermit.idoBase.GENDER_VALUE = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.gender_value;
                    lbusPermit.idoBase.date_of_birth = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.date_of_birth;
                    lbusPermit.idoBase.nationality_value = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value;


                    blPermit lblPermit = new blPermit(lbusPermit);
                    lblPermit.Save();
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
