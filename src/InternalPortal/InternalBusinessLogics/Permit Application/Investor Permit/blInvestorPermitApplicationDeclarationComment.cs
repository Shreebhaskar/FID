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

namespace InternalBusinessLogics
{
   
    [DataContract]
    [Serializable]
    public class blInvestorPermitApplicationDeclarationComment : blBase
    {
        public blInvestorPermitApplicationDeclarationComment(busInvestorPermitApplicationDeclarationComment abusInvestorPermitApplicationDeclarationComment) : base(abusInvestorPermitApplicationDeclarationComment)
        {
            ibusInvestorPermitApplicationDeclarationComment = abusInvestorPermitApplicationDeclarationComment;
            iDLBase = new dlBase(abusInvestorPermitApplicationDeclarationComment.idoBase);
        }
        [DataMember]
        public busInvestorPermitApplicationDeclarationComment ibusInvestorPermitApplicationDeclarationComment { get; private set; }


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
