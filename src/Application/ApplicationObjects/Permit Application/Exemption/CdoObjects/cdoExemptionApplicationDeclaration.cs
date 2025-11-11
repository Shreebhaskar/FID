using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoExemptionApplicationDeclaration : doExemptionApplicationDeclaration
    {
        public cdoExemptionApplicationDeclaration()
        {
            declaration_for_id = PermitApplicationConstants.PermitApplication.document_for_id;

        }
        [DataMember]
        [ITGConfigValueDescription]
        public string declaration_description { get; set; }
    }
}
