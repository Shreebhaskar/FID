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

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationDeclaration : blBase
    {
        public blImmigrationSearchApplicationDeclaration(busImmigrationSearchApplicationDeclaration abusImmigrationSearchApplicationDeclaration) : base(abusImmigrationSearchApplicationDeclaration)
        {
            ibusImmigrationSearchApplicationDeclaration = abusImmigrationSearchApplicationDeclaration;
            iDLBase = new dlBase(abusImmigrationSearchApplicationDeclaration.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationDeclaration ibusImmigrationSearchApplicationDeclaration { get; private set; }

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
