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
    public class blInvestorPermitApplicationEmployedPersonDetail : blBase
    {
        public busInvestorPermitApplicationEmployedPersonDetail ibusInvestorPermitApplicationEmployedPersonDetail { get; set; }
        public blInvestorPermitApplicationEmployedPersonDetail(busInvestorPermitApplicationEmployedPersonDetail abusInvestorPermitApplicationEmployedPersonDetail) : base(abusInvestorPermitApplicationEmployedPersonDetail)
        {
            ibusInvestorPermitApplicationEmployedPersonDetail = abusInvestorPermitApplicationEmployedPersonDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationEmployedPersonDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveInvestorPersonEmployedPositionDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationEmployedPersonDetail != null && ibusInvestorPermitApplicationEmployedPersonDetail.idoBase != null)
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

        public List<busInvestorPermitApplicationEmployedPersonDetail> DeleteCompanyPersonEmployedPositionDetail()
        {
            List<busInvestorPermitApplicationEmployedPersonDetail> lstbusInvestorPermitApplicationEmployedPersonDetail = new List<busInvestorPermitApplicationEmployedPersonDetail>();
            try
            {
                if (ibusInvestorPermitApplicationEmployedPersonDetail != null && ibusInvestorPermitApplicationEmployedPersonDetail.idoBase != null && ibusInvestorPermitApplicationEmployedPersonDetail.idoBase.investor_permit_application_employed_person_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusInvestorPermitApplicationEmployedPersonDetail = dlBase.Select<busInvestorPermitApplicationEmployedPersonDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_COMPANY_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationEmployedPersonDetail.idoBase.investor_permit_application_company_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationEmployedPersonDetail;
        }
    }

}
