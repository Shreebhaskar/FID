using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationDeclarationComment : blBase
    {
        public busExemptionApplicationDeclarationComment ibusExemptionApplicationDeclarationComment { get; set; }
        public blExemptionApplicationDeclarationComment(busExemptionApplicationDeclarationComment abusExemptionApplicationDeclarationComment) : base(abusExemptionApplicationDeclarationComment)
        {
            ibusExemptionApplicationDeclarationComment = abusExemptionApplicationDeclarationComment;
            iDLBase = new dlBase(ibusExemptionApplicationDeclarationComment.idoBase);
        }
        internal void SaveCharacterDeclarationComment()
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
