using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationDeclaration : blBase
    {
        public busExemptionApplicationDeclaration ibusExemptionApplicationDeclaration { get; set; }
        public blExemptionApplicationDeclaration(busExemptionApplicationDeclaration abusExemptionApplicationDeclaration) : base(abusExemptionApplicationDeclaration)
        {
            ibusExemptionApplicationDeclaration = abusExemptionApplicationDeclaration;
            iDLBase = new dlBase(ibusExemptionApplicationDeclaration.idoBase);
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
