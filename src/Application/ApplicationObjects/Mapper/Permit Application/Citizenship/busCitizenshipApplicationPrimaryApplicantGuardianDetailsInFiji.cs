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
    public partial class busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji, this.idoBase);

            this.ientResidentialAddress = new entAddress();
            if (aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.IentResidentialAddress != null)
            {
                this.ientResidentialAddress = aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.IentResidentialAddress;
            }



            if (aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.PlstentCitizenshipGuardianDocuments != null && aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.PlstentCitizenshipGuardianDocuments.Count > 0)
            {
                foreach (var obj in aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.PlstentCitizenshipGuardianDocuments)
                {
                    busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                    lbusCitizenshipApplicationDocuments.GetBus(obj);

                    if(this.ilstbusCitizenshipApplicationDocuments == null)
                    {
                        this.ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
                    }
                    this.ilstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
                }
            }
        }

        public entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = new entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);
            lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.IentResidentialAddress = new entAddress();
            if (this.ientResidentialAddress != null)
            {
                lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.IentResidentialAddress = this.ientResidentialAddress;
            }


            if (this.ilstbusCitizenshipApplicationDocuments != null && this.ilstbusCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (busCitizenshipApplicationDocuments obj in this.ilstbusCitizenshipApplicationDocuments)
                {
                    lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.PlstentCitizenshipGuardianDocuments.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji);

            return lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji;
        }


        public entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist GetProto(List<busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji> lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji, busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist = new entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist();
            foreach (busCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji in lstbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
            {
                lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist.PlstentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.Add(lbusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji.GetProto());
            }

            CommonMapper.SetMessages(abusCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji, lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist);
            return lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist;
        }
    }
}
