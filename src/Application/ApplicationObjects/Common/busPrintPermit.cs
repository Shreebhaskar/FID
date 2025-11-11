using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class busPrintPermit
    {
        [DataMember]
        public string APPLICANT_NAME { get; set; }

        [DataMember]
        public string NATIONALITY { get; set; }

        [DataMember]
        public string DATE_OF_BIRTH { get; set; }

        [DataMember]
        public string GENDER { get; set; }

        [DataMember]
        public string PASSPORT_NUMBER { get; set; }

        [DataMember]
        public string PERMIT_TYPE { get; set; }

        [DataMember]
        public string PERMIT_NUMBER { get; set; }

        [DataMember]
        public string VALIDITY_PERIOD { get; set; }

        [DataMember]
        public string EMPLOYED_AS { get; set; }

        [DataMember]
        public string ORGANIZATION { get; set; }

        [DataMember]
        public string REF_NUMBER { get; set; }

        [DataMember]
        public string PERMIT_CATEGORY { get; set; }


        [DataMember]
        public string EXEMPTION_CATEGORY { get; set; }

        [DataMember]
        public string APPLY_FOR_PERIOD { get; set; }

        [DataMember]
        public string MODIFIED_DATE { get; set; }

        [DataMember]
        public string IS_REMARK_TO_BE_IN_LETTER { get; set; }

        [DataMember]
        public string LETTER_REMARKS { get; set; }

        [DataMember]
        public string STATUS_DESCRIPTION { get; set; }
        [DataMember]
        public string EXEMPTION_TYPE { get; set; }
        [DataMember]
        public string EXEMPTION_TYPE_VALUE { get; set; }

        [DataMember]
        public string EXEMPTION_NUMBER { get; set; }

        [DataMember]
        public string PERMIT_TYPE_VALUE { get; set; }

        [DataMember]
        public List<busPrintPermitDependent> lstbusPrintPermitDependent { get; set; }
    }

    [DataContract]  
    [Serializable]
    public class busPrintPermitDependent
    {
        [DataMember]
        public string DEPENDENT_NAME { get; set; }

        [DataMember]
        public string DEPENDENT_NATIONALITY { get; set; }

        [DataMember]
        public string DEPENDENT_DATE_OF_BIRTH { get; set; }

        [DataMember]
        public string DEPENDENT_PASSPORT_NUMBER { get; set; }

        [DataMember]
        public string DEPENDENT_APPLICATION_NUMBER { get; set; }

        [DataMember]
        public string DEPENDENT_VALIDITY_PERIOD { get; set; }

        [DataMember]
        public string REF_NUMBER { get; set; }

        [DataMember]
        public string PERMIT_NUMBER { get; set; }

       

    }
}
