using ApplicationEntity;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade
    {
        public void GetBus(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            Mapper.GetBus(aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress;
            }

            this.ientSpouseAddress = new entAddress();
            if (aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress != null)
            {
                this.ientSpouseAddress = aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress;
            }
        }

        public entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade GetProto()
        {
            entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            Mapper.GetProto(this.idoBase, lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);

            lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress = this.ientResidentialAddress;
            }
            lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress = new entAddress();
            if (this.ientSpouseAddress != null)
            {
                lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress = this.ientSpouseAddress;
            }

            CommonMapper.SetMessages(this, lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
            return lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }
        public entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist GetProto(List<busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade, busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade abusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist = new entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist();
            foreach (busResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade in lstbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
            {
                lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist.PstentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Add(lbusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto());
            }

            CommonMapper.SetMessages(abusResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade, lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist);
            return lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist;
        }
    }

}
