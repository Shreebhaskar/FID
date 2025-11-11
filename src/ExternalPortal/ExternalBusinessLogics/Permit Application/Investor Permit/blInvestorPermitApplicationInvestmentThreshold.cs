using ApplicationObjects;
using ApplicationUtility;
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
    public class blInvestorPermitApplicationInvestmentThreshold : blBase
    {
        public busInvestorPermitApplicationInvestmentThreshold ibusInvestorPermitApplicationInvestmentThreshold { get; set; }
        public blInvestorPermitApplicationInvestmentThreshold(busInvestorPermitApplicationInvestmentThreshold abusInvestorPermitApplicationInvestmentThreshold) : base(abusInvestorPermitApplicationInvestmentThreshold)
        {
            ibusInvestorPermitApplicationInvestmentThreshold = abusInvestorPermitApplicationInvestmentThreshold;
            iDLBase = new dlBase(ibusInvestorPermitApplicationInvestmentThreshold.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveInvestmentThreshold()
        {
            try
            {
                if (ibusInvestorPermitApplicationInvestmentThreshold != null && ibusInvestorPermitApplicationInvestmentThreshold.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busInvestorPermitApplicationInvestmentThreshold> DeleteCompanyThreshHoldDetail()
        {
            List<busInvestorPermitApplicationInvestmentThreshold> lstbusInvestorPermitApplicationInvestmentThreshold = new List<busInvestorPermitApplicationInvestmentThreshold>();
            try
            {
                if (ibusInvestorPermitApplicationInvestmentThreshold != null && ibusInvestorPermitApplicationInvestmentThreshold.idoBase != null && ibusInvestorPermitApplicationInvestmentThreshold.idoBase.investor_permit_application_investment_threshold_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusInvestorPermitApplicationInvestmentThreshold = dlBase.Select<busInvestorPermitApplicationInvestmentThreshold>(new string[] { "INVESTOR_PERMIT_APPLICATION_COMPANY_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationInvestmentThreshold.idoBase.investor_permit_application_company_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationInvestmentThreshold;
        }
    }
}
