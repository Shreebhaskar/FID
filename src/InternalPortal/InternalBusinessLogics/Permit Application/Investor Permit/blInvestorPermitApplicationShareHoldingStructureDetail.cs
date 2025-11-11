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

namespace InternalBusinessLogics
{

    public class blInvestorPermitApplicationShareHoldingStructureDetail : blBase
    {
        public busInvestorPermitApplicationShareHoldingStructureDetail ibusInvestorPermitApplicationShareHoldingStructureDetail { get; set; }
        public blInvestorPermitApplicationShareHoldingStructureDetail(busInvestorPermitApplicationShareHoldingStructureDetail abusInvestorPermitApplicationShareHoldingStructureDetail) : base(abusInvestorPermitApplicationShareHoldingStructureDetail)
        {
            ibusInvestorPermitApplicationShareHoldingStructureDetail = abusInvestorPermitApplicationShareHoldingStructureDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationShareHoldingStructureDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveShareHoldingDetail()
        {
            try
            {

                if (ibusInvestorPermitApplicationShareHoldingStructureDetail != null && ibusInvestorPermitApplicationShareHoldingStructureDetail.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<busInvestorPermitApplicationShareHoldingStructureDetail> DeleteShareHoldingDetail()
        {
            List<busInvestorPermitApplicationShareHoldingStructureDetail> lstbusInvestorPermitApplicationShareHoldingStructureDetail = new List<busInvestorPermitApplicationShareHoldingStructureDetail>();
            try
            {
                if (ibusInvestorPermitApplicationShareHoldingStructureDetail != null && ibusInvestorPermitApplicationShareHoldingStructureDetail.idoBase != null && ibusInvestorPermitApplicationShareHoldingStructureDetail.idoBase.investor_permit_application_share_holding_structure_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusInvestorPermitApplicationShareHoldingStructureDetail = dlBase.Select<busInvestorPermitApplicationShareHoldingStructureDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationShareHoldingStructureDetail.idoBase.investor_permit_application_primary_applicant_detail_id }).ToList();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationShareHoldingStructureDetail;
        }
    }
}
