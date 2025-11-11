using ApplicationEntity;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busCitizenshipApplicationPrimaryApplicantReferenceDetails
    {
        public void GetBus(entCitizenshipApplicationPrimaryApplicantReferenceDetails aentCitizenshipApplicationPrimaryApplicantReferenceDetails)
        {
            Mapper.GetBus(aentCitizenshipApplicationPrimaryApplicantReferenceDetails, this.idoBase);

            if (aentCitizenshipApplicationPrimaryApplicantReferenceDetails.PlstentCitizenshipReferenceDetailsDocuments != null && aentCitizenshipApplicationPrimaryApplicantReferenceDetails.PlstentCitizenshipReferenceDetailsDocuments.Count > 0)
            {
                foreach (var obj in aentCitizenshipApplicationPrimaryApplicantReferenceDetails.PlstentCitizenshipReferenceDetailsDocuments)
                {
                    busCitizenshipApplicationDocuments lbusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                    lbusCitizenshipApplicationDocuments.GetBus(obj);

                    if (this.ilstbusCitizenshipApplicationDocuments == null)
                    {
                        this.ilstbusCitizenshipApplicationDocuments = new List<busCitizenshipApplicationDocuments>();
                    }
                    this.ilstbusCitizenshipApplicationDocuments.Add(lbusCitizenshipApplicationDocuments);
                }
            }
        }

        public entCitizenshipApplicationPrimaryApplicantReferenceDetails GetProto()
        {
            entCitizenshipApplicationPrimaryApplicantReferenceDetails lentCitizenshipApplicationPrimaryApplicantReferenceDetails = new entCitizenshipApplicationPrimaryApplicantReferenceDetails();
            Mapper.GetProto(this.idoBase, lentCitizenshipApplicationPrimaryApplicantReferenceDetails);

            if (this.ilstbusCitizenshipApplicationDocuments != null && this.ilstbusCitizenshipApplicationDocuments.Count > 0)
            {
                foreach (busCitizenshipApplicationDocuments obj in this.ilstbusCitizenshipApplicationDocuments)
                {
                    lentCitizenshipApplicationPrimaryApplicantReferenceDetails.PlstentCitizenshipReferenceDetailsDocuments.Add(obj.GetProto());
                }
            }


            CommonMapper.SetMessages(this, lentCitizenshipApplicationPrimaryApplicantReferenceDetails);

            return lentCitizenshipApplicationPrimaryApplicantReferenceDetails;
        }
    }
}
