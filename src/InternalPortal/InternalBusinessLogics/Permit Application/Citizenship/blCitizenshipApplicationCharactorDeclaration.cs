using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blCitizenshipApplicationCharactorDeclaration : blBase
    {
        public blCitizenshipApplicationCharactorDeclaration(busCitizenshipApplicationCharactorDeclaration abusCitizenshipApplicationCharactorDeclaration) : base(abusCitizenshipApplicationCharactorDeclaration)
        {
            ibusCitizenshipApplicationCharactorDeclaration = abusCitizenshipApplicationCharactorDeclaration;
            iDLBase = new dlBase(abusCitizenshipApplicationCharactorDeclaration.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationCharactorDeclaration ibusCitizenshipApplicationCharactorDeclaration { get; private set; }

        public void SaveCharacterDeclaration()
        {
            try
            {
                if (ibusCitizenshipApplicationCharactorDeclaration != null && ibusCitizenshipApplicationCharactorDeclaration.idoBase != null)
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
