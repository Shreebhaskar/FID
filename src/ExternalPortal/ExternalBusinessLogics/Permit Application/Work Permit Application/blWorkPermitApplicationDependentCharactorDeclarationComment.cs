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

namespace ExternalBusinessLogics.Permit_Application.Work_Permit_Application
{
  

    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationDependentCharactorDeclarationComment : blBase
    {
        public blWorkPermitApplicationDependentCharactorDeclarationComment(busWorkPermitApplicationDependentCharactorDeclarationComment abusWorkPermitApplicationDependentCharactorDeclarationComment) : base(abusWorkPermitApplicationDependentCharactorDeclarationComment)
        {
            ibusWorkPermitApplicationDependentCharactorDeclarationComment = abusWorkPermitApplicationDependentCharactorDeclarationComment;
            iDLBase = new dlBase(abusWorkPermitApplicationDependentCharactorDeclarationComment.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationDependentCharactorDeclarationComment ibusWorkPermitApplicationDependentCharactorDeclarationComment { get; private set; }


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
