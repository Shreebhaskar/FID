using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicationApplicantOtherCurrentPassport 
    {
        public void GetBus(entImmigrationSearchApplicationApplicantOtherCurrentPassport aentImmigrationSearchApplicationApplicantOtherCurrentPassport)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationApplicantOtherCurrentPassport, this.idoBase);
        }

        public entImmigrationSearchApplicationApplicantOtherCurrentPassport GetProto()
        {
            entImmigrationSearchApplicationApplicantOtherCurrentPassport lentImmigrationSearchApplicationApplicantOtherCurrentPassport = new entImmigrationSearchApplicationApplicantOtherCurrentPassport();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationApplicantOtherCurrentPassport);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationApplicantOtherCurrentPassport);

            return lentImmigrationSearchApplicationApplicantOtherCurrentPassport;
        }
    }
}
