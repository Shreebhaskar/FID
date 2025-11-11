using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoInstitutionContactPermitType : doInstitutionContactsPermitType
    {
        public cdoInstitutionContactPermitType()
        {
            contact_permit_type_id = InstitutionRegistrationConstants.InstitutionRegistration.contact_permit_type;
            is_checked = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string contact_permit_type_description { get; set; }
    }
}
