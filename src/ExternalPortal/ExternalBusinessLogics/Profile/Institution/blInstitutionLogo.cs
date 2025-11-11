using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionLogo : blBase
    {
        public blInstitutionLogo(busInstitutionLogo abusInstitutionLogo) : base(abusInstitutionLogo)
        {
            ibusInstitutionLogo = abusInstitutionLogo;
            iDLBase = new dlBase(abusInstitutionLogo.idoBase);
        }

        [DataMember]
        public busInstitutionLogo ibusInstitutionLogo { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void UploadInstitutionLogo()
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
