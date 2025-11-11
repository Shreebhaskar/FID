using ApplicationConstants;
using Galaxy.Common;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract]
    [Serializable]
    public class cdoAddress : doAddress
    {
        public cdoAddress()
        {
            tikina_id = MasterConstants.Address.Tikina_Id;
            city_village_id = MasterConstants.Address.City_or_Village_Id;
            island_id = MasterConstants.Address.Island_Id;
            province_id = MasterConstants.Address.Province_Id;
            country_id = MasterConstants.nationality_id;
            reference_type_id = MasterConstants.Address.ReferenceType.ReferenceType_id;
        }

        [ITGConfigValueDescription]
        [DataMember]
        public string island_description { get; set; }
        [ITGConfigValueDescription]
        [DataMember]
        public string province_description { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string country_description { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string tikina_description { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string city_village_description { get; set; }

        [DataMember]
        public long previous_update_seq { get; set; }

        [DataMember]
        public string existing_data { get; set; }

        [DataMember]
        public string country_type { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string division_description { get; set; }

        private string _address_type { get; set; }
        private string _full_address { get; set; }

        [ITGIgnoreProto]
        [DataMember]
        public string address_type
        {
            get
            {
                _address_type = MasterConstants.Address.Is_Local_Address;

                if (string.Equals(country_type, MasterConstants.Address.Country_Type_Foreign))
                    _address_type = MasterConstants.Address.Is_Foreign_Address;

                return _address_type;
            }
        }

        [ITGIgnoreProto]
        [DataMember]
        public string full_address
        {
            get
            {
                var separator = ",";
                _full_address = string.Empty;
                if (string.Equals(address_type, MasterConstants.Address.Is_Local_Address))
                {
                    _full_address += (line_1 != null) ? line_1 + separator : string.Empty;
                    _full_address += (line_2 != null) ? line_2 + separator : string.Empty;
                    _full_address += (country_description != null) ? country_description + separator : string.Empty;
                    _full_address += (province_description != null) ? province_description + separator : string.Empty;
                    _full_address += (island_description != null) ? island_description + separator : string.Empty;
                    _full_address += (tikina_description != null) ? tikina_description + separator : string.Empty;
                    _full_address += (city_village_description != null) ? city_village_description + separator : string.Empty;
                    _full_address = _full_address.Trim(',');
                }
                else
                {
                    _full_address += (line_1 != null) ? line_1 + separator : string.Empty;
                    _full_address += (line_2 != null) ? line_2 + separator : string.Empty;
                    _full_address += (country_description != null) ? country_description + separator : string.Empty;
                    _full_address += (province_state != null) ? province_state + separator : string.Empty;
                    _full_address += (island_district != null) ? island_district + separator : string.Empty;
                    _full_address = _full_address.Trim(',');
                }

                return _full_address;
            }
        }
    }
}
