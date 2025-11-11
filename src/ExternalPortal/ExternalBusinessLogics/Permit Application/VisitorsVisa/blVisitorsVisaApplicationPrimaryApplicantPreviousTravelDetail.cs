using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail abusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail) : base(abusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = abusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase);
        }
        public busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }


        public List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail()
        {
            ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.errorMsgList = new List<uMessage>();
            List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> ilsbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase != null)
                {
                    if (ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.errorMsgList != null || ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.errorMsgList.Count == 0)
                    {
                        Save();
                        if (ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_detail_id > 0 || ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.errorMsgList.Count == 0)
                        {
                            ilsbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return ilsbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail;
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(long visitors_visa_application_primary_applicant_travel_detail_id)
        {
            List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>(); 
            try
            {
                lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = dlBase.Select<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>(new string[] { "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                   new string[] { "=" }, new object[] { visitors_visa_application_primary_applicant_travel_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail;
        }

        public List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail()
        {

            List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail> ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = new List<busVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail>();
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail != null && ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase != null && ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_previous_travel_detail_id > 0)
                {
                    Open();
                    long VisitorvisaPrimaryApplicantId = ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_detail_id;

                    HardDelete();

                    ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(VisitorvisaPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return ilstbusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail;

        }

        public void OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail()
        {
            try
            {
                if(ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase != null && ibusVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail.idoBase.visitors_visa_application_primary_applicant_previous_travel_detail_id > 0)
                {
                    Open();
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
