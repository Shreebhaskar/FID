using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busImmigrationSearchApplicantExemptionbyDesentQualify
    {
        public void GetBus(entImmigrationSearchApplicantExemptionbyDesentQualify aentImmigrationSearchApplicantExemptionbyDesentQualify)
        {
            Mapper.GetBus(aentImmigrationSearchApplicantExemptionbyDesentQualify, this.idoBase);
        }

        public entImmigrationSearchApplicantExemptionbyDesentQualify GetProto()
        {
            entImmigrationSearchApplicantExemptionbyDesentQualify lentImmigrationSearchApplicantExemptionbyDesentQualify = new entImmigrationSearchApplicantExemptionbyDesentQualify();
            Mapper.GetProto(this.idoBase, lentImmigrationSearchApplicantExemptionbyDesentQualify);
            CommonMapper.SetMessages(this, lentImmigrationSearchApplicantExemptionbyDesentQualify);

            return lentImmigrationSearchApplicantExemptionbyDesentQualify;
        }
    }
}
