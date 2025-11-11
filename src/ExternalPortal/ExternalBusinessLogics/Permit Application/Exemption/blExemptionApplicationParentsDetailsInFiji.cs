using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;

namespace ExternalBusinessLogics
{
    public class blExemptionApplicationParentsDetailsInFiji : blBase
    {
        public busExemptionApplicationParentsDetailsInFiji ibusExemptionApplicationParentsDetailsInFiji { get; set; }
        public blExemptionApplicationParentsDetailsInFiji(busExemptionApplicationParentsDetailsInFiji abusExemptionApplicationParentsDetailsInFiji) : base(abusExemptionApplicationParentsDetailsInFiji)
        {
            ibusExemptionApplicationParentsDetailsInFiji = abusExemptionApplicationParentsDetailsInFiji;
            iDLBase = new dlBase(ibusExemptionApplicationParentsDetailsInFiji.idoBase);
        }
        [DataMember]
        public busPermitApplication ibusPermitApplication { get; private set; }
        public List<busExemptionApplicationParentsDetailsInFiji> SaveExemptionApplicationParentsDetailsInFiji()
        {
            ibusExemptionApplicationParentsDetailsInFiji.errorMsgList = new List<uMessage>();
            List<busExemptionApplicationParentsDetailsInFiji> lstbusExemptionApplicationParentsDetailsInFiji = new List<busExemptionApplicationParentsDetailsInFiji>();
            try
            {
                if (ibusExemptionApplicationParentsDetailsInFiji != null && ibusExemptionApplicationParentsDetailsInFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                   // SaveExemptionApplicationPrimaryApplicantDetail();
                    if (ibusExemptionApplicationParentsDetailsInFiji.errorMsgList != null || ibusExemptionApplicationParentsDetailsInFiji.errorMsgList.Count == 0)
                    {                                               
                        
                        Save();
                        if (ibusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_primary_applicant_detail_id > 0)
                        {
                            lstbusExemptionApplicationParentsDetailsInFiji = LoadExemptionApplicationParentsDetailsInFiji(ibusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusExemptionApplicationParentsDetailsInFiji;
        }
        


        public void SaveExemptionApplicationPrimaryApplicantDetail()
        {
            try
            {
                //ValidateMandatoryFieldsOfExemptionApplicationPrimaryApplicantDetail();
                if (ibusPermitApplication.errorMsgList == null || ibusPermitApplication.errorMsgList.Count == 0)
                {
                    blExemptionApplicationPrimaryApplicantDetail lblExemptionApplicationPrimaryApplicantDetail = new blExemptionApplicationPrimaryApplicantDetail(ibusPermitApplication.ibusExemptionApplication.ibusExemptionApplicationPrimaryApplicantDetail);
                    lblExemptionApplicationPrimaryApplicantDetail.SaveExemptionApplicationPrimaryApplicantDetail();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<busExemptionApplicationParentsDetailsInFiji> LoadExemptionApplicationParentsDetailsInFiji(long exemption_application_primary_applicant_detail_id)
        {
            List<busExemptionApplicationParentsDetailsInFiji> lstbusExemptionApplicationParentsDetailsInFiji = new List<busExemptionApplicationParentsDetailsInFiji>();
            try
            {
                lstbusExemptionApplicationParentsDetailsInFiji = dlBase.Select<busExemptionApplicationParentsDetailsInFiji>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { exemption_application_primary_applicant_detail_id }).ToList();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationParentsDetailsInFiji;
        }
        public void OpenExemptionApplicationParentsDetailsInFiji()
        {
            try
            {
                if (ibusExemptionApplicationParentsDetailsInFiji.idoBase != null && ibusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_parents_details_in_fiji_id > 0)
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
        public List<busExemptionApplicationParentsDetailsInFiji> DeleteExemptionApplicationParentsDetailsInFiji()
        {
            List<busExemptionApplicationParentsDetailsInFiji> lstbusExemptionApplicationParentsDetailsInFiji = new List<busExemptionApplicationParentsDetailsInFiji>();
            try
            {
                if (ibusExemptionApplicationParentsDetailsInFiji != null && ibusExemptionApplicationParentsDetailsInFiji.idoBase != null && ibusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_parents_details_in_fiji_id > 0)
                {
                    Open();
                    long exemptionPrimaryApplicantId = ibusExemptionApplicationParentsDetailsInFiji.idoBase.exemption_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusExemptionApplicationParentsDetailsInFiji = LoadExemptionApplicationParentsDetailsInFiji(exemptionPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusExemptionApplicationParentsDetailsInFiji;
        }
       

    }
}
