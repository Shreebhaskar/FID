using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busPermitApplicationPaymentDetails : busBase
    {
        [DataMember]
        public long permit_application_id { get; set; }

        [DataMember]
        public string permit_application_no { get; set; }
        [DataMember]
        public string permit_number { get; set; }

        [DataMember]
        public string date_of_birth { get; set; }

        [DataMember]
        public string passport_number { get; set; }

        [DataMember]
        public string applicant_name { get; set; }

        [DataMember]
        public string application_type_description { get; set; }

        [DataMember]
        public string permit_type_description { get; set; }

        [DataMember]
        public string permit_category_description { get; set; }

        [DataMember]
        public string application_category_description { get; set; }

        [DataMember]
        public DateTime? applied_date { get; set; }

        [DataMember]
        public string status_description { get; set; }

        [DataMember]
        public string application_fees_description { get; set; }

        [DataMember]
        public decimal appication_fees { get; set; }

        [DataMember]
        public decimal application_fees_tax { get; set; }

        [DataMember]
        public string issuance_fees_description { get; set; }

        [DataMember]
        public decimal issuance_fees { get; set; }

        [DataMember]
        public decimal total_amount  { get; set; }

        [DataMember]
        public decimal issuance_fees_tax {  get; set; }
        [DataMember]
        public string permit_type_value { get; set; }

        [DataMember]
        public int permit_type_id { get; set; }

        [DataMember]
        public string payment_amount_in_words {  get; set; }

        [DataMember]
        public string receipt_no { get; set; }

        [DataMember]
        public DateTime? receipt_date { get; set; }

        [DataMember]
        public string payment_mode { get; set; }

        [DataMember]
        public string payment_Response { get; set; }

        [DataMember]
        public string cashier_name { get; set; }

        [DataMember]
        public string tin_no { get; set; }

        [DataMember]
        public string email_id { get; set; }

        [DataMember]
        public long receipt_id { get; set; }

        [DataMember]
        public string permit_app_no { get; set; }

        [DataMember]
        public string cheque_no {  get; set; }

        [DataMember]
        public string organization_name { get; set; }

        [DataMember]
        public string permit_catagory_value { get; set; }

        [DataMember]
        public decimal transaction_fees { get; set; }

        [DataMember]
        public decimal total_payment { get; set; }

    }
}
