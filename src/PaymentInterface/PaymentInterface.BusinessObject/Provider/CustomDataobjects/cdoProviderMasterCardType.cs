using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    public class cdoProviderMasterCardType : doProviderMasterCardType
    {
        public cdoProviderMasterCardType()
        {
            card_type_name_id = PaymentInterfaceConstants.ProviderMaster.CardTypeName.CARD_TYPE_NAME_ID;
            card_type_id = PaymentInterfaceConstants.ProviderMaster.CardType.CARD_TYPE_ID;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string card_type_name_description { get; set; }
        [DataMember]
        [ITGConfigValueDescription]
        public string card_type_description { get; set; }

        [DataMember]
        public decimal provider_fees_amount { get; set; }
        [DataMember]
        public decimal total_amount_to_pay { get; set; }
    }
}
