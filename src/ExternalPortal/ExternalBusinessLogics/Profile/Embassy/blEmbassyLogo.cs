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
    public class blEmbassyLogo : blBase
    {
        public blEmbassyLogo(busEmbassyLogo abusEmbassyLogo) : base(abusEmbassyLogo)
        {
            ibusEmbassyLogo = abusEmbassyLogo;
            iDLBase = new dlBase(abusEmbassyLogo.idoBase);
        }

        [DataMember]
        public busEmbassyLogo ibusEmbassyLogo { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void UploadEmbassyLogo()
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
