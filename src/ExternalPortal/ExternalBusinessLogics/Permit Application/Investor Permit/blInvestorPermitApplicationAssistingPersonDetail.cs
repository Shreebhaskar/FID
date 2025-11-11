using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Math;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Workflow.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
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
