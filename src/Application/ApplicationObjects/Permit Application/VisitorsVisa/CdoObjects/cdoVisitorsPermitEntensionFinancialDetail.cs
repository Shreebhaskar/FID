using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoVisitorsPermitEntensionFinancialDetail : doVisitorsPermitEntensionFinancialDetail
    {
        public cdoVisitorsPermitEntensionFinancialDetail()
        {
            financial_datails_id = 4057;
            type_of_financial_support_id = 4052;
            relationship_id = 4059;

        }

        [DataMember]
        [ITGConfigValueDescription]
        public string financial_datails_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string type_of_financial_support_description { get; set; }


        [DataMember]
        [ITGConfigValueDescription]
        public string relationship_description { get; set; }

    }
}
