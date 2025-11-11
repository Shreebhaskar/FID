using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationCharactorDeclaration : blBase
    {
        public busExemptionApplicationCharactorDeclaration ibusExemptionApplicationCharactorDeclaration { get; set; }
        public blExemptionApplicationCharactorDeclaration(busExemptionApplicationCharactorDeclaration abusExemptionApplicationCharactorDeclaration) : base(abusExemptionApplicationCharactorDeclaration)
        {
            ibusExemptionApplicationCharactorDeclaration = abusExemptionApplicationCharactorDeclaration;
            iDLBase = new dlBase(ibusExemptionApplicationCharactorDeclaration.idoBase);
        }
        internal void SaveCharacterDeclaration()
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
