using Galaxy.Common;
using System.Runtime.Serialization;


namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    public class cdoProviderMaster : doProviderMaster
    {
        public cdoProviderMaster()
        {
            status_id = 202;
            provider_type_id = 601;
            provider_category_id = 205;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string provider_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string provider_category_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        public string strproviderlogo { get; set; }
    }
}
