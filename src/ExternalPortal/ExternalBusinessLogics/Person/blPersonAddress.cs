using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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
    public class blPersonAddress : blBase
    {
        public blPersonAddress(busPersonAddress abusPersonAddress) : base(abusPersonAddress)
        {
            ibusPersonAddress = abusPersonAddress;
            iDLBase = new dlBase(abusPersonAddress.idoBase);
        }

        [DataMember]
        public busPersonAddress ibusPersonAddress { get; private set; }

        internal void SavePersonAddress()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
