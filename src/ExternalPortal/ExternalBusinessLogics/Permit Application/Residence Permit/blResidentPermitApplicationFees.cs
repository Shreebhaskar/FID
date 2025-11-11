using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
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
    public class blResidentPermitApplicationFees : blBase
    {
        public blResidentPermitApplicationFees(busResidentPermitApplicationFees abusResidentPermitApplicationFees) : base(abusResidentPermitApplicationFees)
        {
            ibusResidentPermitApplicationFees = abusResidentPermitApplicationFees;
            iDLBase = new dlBase(ibusResidentPermitApplicationFees.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationFees ibusResidentPermitApplicationFees { get; private set; }

        public void SaveResidentPermitApplicationFees()
        {
            try
            {
                if(ibusResidentPermitApplicationFees != null && ibusResidentPermitApplicationFees.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
    }
}
