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
    public partial class busImmigrationSearchApplicationApplicantOtherPreviousPassport 
    {
        public void GetBus(entImmigrationSearchApplicationApplicantOtherPreviousPassport aentImmigrationSearchApplicationApplicantOtherPreviousPassport)
        {
            Mapper.GetBus(aentImmigrationSearchApplicationApplicantOtherPreviousPassport, this.idoBase);
        }

        public entImmigrationSearchApplicationApplicantOtherPreviousPassport GetProto()
        {
            entImmigrationSearchApplicationApplicantOtherPreviousPassport lentImmigrationSearchApplicationApplicantOtherPreviousPassport = new entImmigrationSearchApplicationApplicantOtherPreviousPassport();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicationApplicantOtherPreviousPassport);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicationApplicantOtherPreviousPassport);

            return lentImmigrationSearchApplicationApplicantOtherPreviousPassport;
        }
    }
}
