using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
   
    [DataContract]
    [Serializable]
    public class blInvestorPermitApplicationAssistingPersonDeclarationComment : blBase
    {
        public busInvestorPermitApplicationAssistingPersonDeclarationComment ibusInvestorPermitApplicationAssistingPersonDeclarationComment { get; set; }
        public blInvestorPermitApplicationAssistingPersonDeclarationComment(busInvestorPermitApplicationAssistingPersonDeclarationComment abusInvestorPermitApplicationAssistingPersonDeclarationComment) : base(abusInvestorPermitApplicationAssistingPersonDeclarationComment)
        {
            ibusInvestorPermitApplicationAssistingPersonDeclarationComment = abusInvestorPermitApplicationAssistingPersonDeclarationComment;
            iDLBase = new dlBase(ibusInvestorPermitApplicationAssistingPersonDeclarationComment.idoBase);
        }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveDeclarationComment()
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
