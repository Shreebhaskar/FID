using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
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
    public class blInvestorPermitApplicationEmployerDeclaration : blBase
    {
        public blInvestorPermitApplicationEmployerDeclaration(busInvestorPermitApplicationEmployerDeclaration abusInvestorPermitApplicationEmployerDeclaration) : base(abusInvestorPermitApplicationEmployerDeclaration)
        {
            ibusInvestorPermitApplicationEmployerDeclaration = abusInvestorPermitApplicationEmployerDeclaration;
            iDLBase = new dlBase(abusInvestorPermitApplicationEmployerDeclaration.idoBase);
        }

        [DataMember]
        public busInvestorPermitApplicationEmployerDeclaration ibusInvestorPermitApplicationEmployerDeclaration { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveInvestorPermitApplicationEmployerDeclaration()
        {
            try
            {
                if(ibusInvestorPermitApplicationEmployerDeclaration != null && ibusInvestorPermitApplicationEmployerDeclaration.idoBase != null)
                {
                    Save();
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
