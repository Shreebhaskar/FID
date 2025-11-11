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
    public class blResidentPermitApplicationCharactorDeclarationComments : blBase
    {
        public blResidentPermitApplicationCharactorDeclarationComments(busResidentPermitApplicationCharactorDeclarationComments abusResidentPermitApplicationCharactorDeclarationComments) : base(abusResidentPermitApplicationCharactorDeclarationComments)
        {
            ibusResidentPermitApplicationCharactorDeclarationComments = abusResidentPermitApplicationCharactorDeclarationComments;
            iDLBase = new dlBase(abusResidentPermitApplicationCharactorDeclarationComments.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationCharactorDeclarationComments ibusResidentPermitApplicationCharactorDeclarationComments { get; private set; }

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
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
