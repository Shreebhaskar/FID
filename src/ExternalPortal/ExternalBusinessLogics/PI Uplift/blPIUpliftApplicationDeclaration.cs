using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPiUpliftApplicationDeclaration : blBase
    {
        public blPiUpliftApplicationDeclaration(busPiUpliftApplicationDeclaration abusPiUpliftApplicationDeclaration) : base(abusPiUpliftApplicationDeclaration)
        {
            ibusPiUpliftApplicationDeclaration = abusPiUpliftApplicationDeclaration;
            iDLBase = new dlBase(abusPiUpliftApplicationDeclaration.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationDeclaration ibusPiUpliftApplicationDeclaration { get; private set; }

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
