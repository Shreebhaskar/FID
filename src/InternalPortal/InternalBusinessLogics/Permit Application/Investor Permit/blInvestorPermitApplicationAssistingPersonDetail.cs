using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Math;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public  class blInvestorPermitApplicationAssistingPersonDetail : blBase
    {
        public busInvestorPermitApplicationAssistingPersonDetail ibusInvestorPermitApplicationAssistingPersonDetail { get; set; }
        public blInvestorPermitApplicationAssistingPersonDetail(busInvestorPermitApplicationAssistingPersonDetail abusInvestorPermitApplicationAssistingPersonDetail):base (abusInvestorPermitApplicationAssistingPersonDetail)
        {
            ibusInvestorPermitApplicationAssistingPersonDetail = abusInvestorPermitApplicationAssistingPersonDetail;
            iDLBase = new dlBase(ibusInvestorPermitApplicationAssistingPersonDetail.idoBase);
        }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveAssistingDetail()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
