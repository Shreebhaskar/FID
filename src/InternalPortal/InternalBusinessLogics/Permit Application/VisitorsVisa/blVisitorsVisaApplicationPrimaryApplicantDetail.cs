using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalBusinessLogics;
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
                            string query = "SELECT APA.* FROM APP_PERMIT_APPLICATION APA WITH(NOLOCK) WHERE PERMIT_APPLICATION_ID = (SELECT PERMIT_APPLICATION_ID FROM APP_VISITORS_VISA_APPLICATION WITH(NOLOCK) WHERE VISITORS_VISA_APPLICATION_ID = (SELECT VISITORS_VISA_APPLICATION_ID FROM APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL WITH(NOLOCK) WHERE VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID = @VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID))";

                            var lbusPermitApplication = dlBase.Select<busPermitApplication>( query, new string[] { "@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new object[] { ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id } ).FirstOrDefault();

                            if (lbusPermitApplication != null && lbusPermitApplication.idoBase.application_type_value == PermitApplicationConstants.PermitApplication.Application_New)
                            {
                                UpdateVisaAfterApplicationDetailsChange();
                            }
                            else
                            {
                                UpdatePermitAfterApplicationDetailsChange();
                            }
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

        private void UpdateVisaAfterApplicationDetailsChange()
        {
            busVisa lbusVisa = new busVisa();
            try
            {
                string query = "SELECT APT.* FROM\r\nAPP_PERMIT_APPLICATION APA WITH(NOLOCK) \r\nLEFT JOIN APP_VISITORS_VISA_APPLICATION AVP WITH(NOLOCK)  ON AVP.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID \r\nLEFT JOIN APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL  AVG WITH(NOLOCK) \r\nON AVG.VISITORS_VISA_APPLICATION_ID = AVP.VISITORS_VISA_APPLICATION_ID \r\nleft join APP_VISA APT with(nolock) ON APT.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID \r\nWHERE AVG.VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID=@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID";

                lbusVisa = dlBase.Select<busVisa>(query, new string[] { "@VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new object[] { ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.visitors_visa_application_primary_applicant_detail_id }).LastOrDefault();

                if (lbusVisa != null && lbusVisa.idoBase != null)
                {
                    lbusVisa.idoBase.first_name = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.given_names;
                    lbusVisa.idoBase.last_name = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.surname;
                    lbusVisa.idoBase.gender_value = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.gender_value;
                    lbusVisa.idoBase.date_of_birth = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.date_of_birth;
                    lbusVisa.idoBase.nationality_value = ibusVisitorsVisaApplicationPrimaryApplicantDetail.idoBase.nationality_value;


                    blVisa lblVisa = new blVisa(lbusVisa);
                    lblVisa.Save();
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
