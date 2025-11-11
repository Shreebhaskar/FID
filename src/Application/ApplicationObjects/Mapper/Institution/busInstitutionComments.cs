using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInstitutionComments 
    {
        public void GetBus(entInstitutionComments aentInstitutionComments)
        {
            Mapper.GetBus(aentInstitutionComments, this.idoBase);
        }

        public entInstitutionComments GetProto()
        {
            entInstitutionComments lentInstitutionComments = new entInstitutionComments();
            Mapper.GetProto(this.idoBase, lentInstitutionComments);

            CommonMapper.SetMessages(this, lentInstitutionComments);
            return lentInstitutionComments;
        }
    }
}
