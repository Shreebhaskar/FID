using ApplicationObjects;
using ApplicationServiceUtility;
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

    public class blInvestorPermitApplicationCompanyDetail : blBase
    {
        public busInvestorPermitApplicationCompanyDetail ibusInvestorPermitApplicationCompanyDetail { get; set; }
        public blInvestorPermitApplicationCompanyDetail(busInvestorPermitApplicationCompanyDetail abusInvestorPermitApplicationCompanyDetail) : base(abusInvestorPermitApplicationCompanyDetail)
        {
            ibusInvestorPermitApplicationCompanyDetail = abusInvestorPermitApplicationCompanyDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationCompanyDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            base.BeforeSave();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusInvestorPermitApplicationCompanyDetail;
        }

        internal void SaveInvestorPermitApplicationCompanyDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationCompanyDetail != null && ibusInvestorPermitApplicationCompanyDetail.idoBase != null)
                {
                    if (ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress != null)
                    {
                        srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                        ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress = lsrvMasterServiceUtility.SavePortalAddress(ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress);

                        ibusInvestorPermitApplicationCompanyDetail.idoBase.organization_address_id = ibusInvestorPermitApplicationCompanyDetail.ientcompanyAddress.AddressId;
                    }
                    Save();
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
