using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blVisitorsVisaApplicationCharactorDeclaration : blBase
    {
        public busVisitorsVisaApplicationCharactorDeclaration ibusVisitorsVisaApplicationCharactorDeclaration { get; set; }
        public blVisitorsVisaApplicationCharactorDeclaration(busVisitorsVisaApplicationCharactorDeclaration abusVisitorsVisaApplicationCharactorDeclaration) : base(abusVisitorsVisaApplicationCharactorDeclaration)
        {
            ibusVisitorsVisaApplicationCharactorDeclaration = abusVisitorsVisaApplicationCharactorDeclaration;
            iDLBase = new dlBase(ibusVisitorsVisaApplicationCharactorDeclaration.idoBase);
        }

        internal void SaveCharacterDeclaration()
        {
            try
            {
                if(ibusVisitorsVisaApplicationCharactorDeclaration != null && ibusVisitorsVisaApplicationCharactorDeclaration.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
