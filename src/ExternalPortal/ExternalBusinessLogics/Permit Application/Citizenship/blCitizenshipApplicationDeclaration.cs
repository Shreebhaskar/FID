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
    public class blCitizenshipApplicationDeclaration : blBase
    {
        public blCitizenshipApplicationDeclaration(busCitizenshipApplicationDeclaration abusCitizenshipApplicationDeclaration) : base(abusCitizenshipApplicationDeclaration)
        {
            ibusCitizenshipApplicationDeclaration = abusCitizenshipApplicationDeclaration;
            iDLBase = new dlBase(abusCitizenshipApplicationDeclaration.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationDeclaration ibusCitizenshipApplicationDeclaration { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveApplicationDeclaration()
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
