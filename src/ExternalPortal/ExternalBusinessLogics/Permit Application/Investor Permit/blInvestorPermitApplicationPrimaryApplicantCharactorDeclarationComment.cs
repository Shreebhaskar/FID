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
    public class blInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment : blBase
    {
        public blInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment(busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment abusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment) : base(abusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment)
        {
            ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment = abusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment;
            iDLBase = new dlBase(abusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment.idoBase);
        }

        [DataMember]
        public busInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment ibusInvestorPermitApplicationPrimaryApplicantCharactorDeclarationComment { get; private set; }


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
