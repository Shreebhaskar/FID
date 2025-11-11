using ApplicationConstants;
using ApplicationUtility;
using Galaxy.Common;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [Serializable]
    [DataContract]
    public class cdoDocumentFile : doDocumentFile
    {
        public cdoDocumentFile()
        {
            reference_type_id = MasterConstants.Address.ReferenceType.ReferenceType_id;
        }

        [DataMember]
        public string uploaded_by_fullname { get; set; }

        [DataMember]
        public string base64_file_content { get; set; }

        [ITGIgnoreProto]
        [DataMember]
        public byte[] byte_file_content { get; set; }

        [DataMember]
        public string previous_document_file_name { get; set; }

        [DataMember]
        public string is_new_file { get; set; }

        private string _get_actual_file_type { get; set; }



    }
}
