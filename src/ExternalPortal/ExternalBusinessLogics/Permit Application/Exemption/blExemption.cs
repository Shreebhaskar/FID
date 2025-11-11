using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;

namespace ExternalBusinessLogics
{
    public class blExemption : blBase
    {
        public busExemption ibusExemption { get; set; }
        public blExemption(busExemption abusExemption) : base(abusExemption)
        {
            ibusExemption = abusExemption;
            iDLBase = new dlBase(ibusExemption.idoBase);
        }
        public void SaveExemption()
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
