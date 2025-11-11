using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress;
            }

            this.ientSpouseAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress != null)
            {
                this.ientSpouseAddress = aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress;
            }
        }

        public entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);


            lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentResidentialAddress = this.ientResidentialAddress;
            }
            lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress = new entAddress();
            if (this.ientSpouseAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.IentSpouseAddress = this.ientSpouseAddress;
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade);
            return lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }

        public entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist GetProto(List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade,busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist = new entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist();
            foreach (busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade in lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
            {
                lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist.PstentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Add(lbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.GetProto());
            }

            CommonMapper.SetMessages(abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade, lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist);
            return lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist;
        }
    }
}
