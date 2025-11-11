using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace PolicePortal.BusinessObject
{
    [Serializable]
    [DataContract]
    public class cdoPolicePortalUploadDocument : doPolicePortalUploadDocument
    {
        public cdoPolicePortalUploadDocument()
        {
            report_type_id = PolicePortalConstants.PolicePortal.report_type_id;
            uploaded_document_status_id = PolicePortalConstants.PolicePortal.uploaded_document_status_id;
            nationality_id = PolicePortalConstants.PolicePortal.nationality_id;
        }

        [DataMember]
        public string uploaded_by_fullname { get; set; }

        [DataMember]
        public string request_by_full_name { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string report_type_description { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string uploaded_document_status_description { get; set; }

        [ITGConfigValueDescription]
        [DataMember]
        public string nationality_description { get; set; }

    }
}