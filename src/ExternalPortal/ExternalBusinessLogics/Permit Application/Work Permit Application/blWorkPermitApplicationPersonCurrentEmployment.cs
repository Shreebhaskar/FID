using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationPersonCurrentEmployment : blBase
    {
        public blWorkPermitApplicationPersonCurrentEmployment(busWorkPermitApplicationPersonCurrentEmployment abusWorkPermitApplicationPersonCurrentEmployment) : base(abusWorkPermitApplicationPersonCurrentEmployment)
        {
            ibusWorkPermitApplicationPersonCurrentEmployment = abusWorkPermitApplicationPersonCurrentEmployment;
            iDLBase = new dlBase(abusWorkPermitApplicationPersonCurrentEmployment.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPersonCurrentEmployment ibusWorkPermitApplicationPersonCurrentEmployment { get; private set; }

        internal void SaveWorkPermitApplicationPrimaryApplicantCurrentEmployment()
        {
            try
            {
                if(ibusWorkPermitApplicationPersonCurrentEmployment!=null&&ibusWorkPermitApplicationPersonCurrentEmployment.idoBase!=null)
                {
                    if (ibusWorkPermitApplicationPersonCurrentEmployment.ientAddress != null)
                    {
                        srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                        ibusWorkPermitApplicationPersonCurrentEmployment.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant_current_employment_address;
                        ibusWorkPermitApplicationPersonCurrentEmployment.ientAddress= lsrvMasterServiceUtility.SavePortalAddress(ibusWorkPermitApplicationPersonCurrentEmployment.ientAddress);

                        ibusWorkPermitApplicationPersonCurrentEmployment.idoBase.business_or_organization_address_id = ibusWorkPermitApplicationPersonCurrentEmployment.ientAddress.AddressId;
                    }
                    Save();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
