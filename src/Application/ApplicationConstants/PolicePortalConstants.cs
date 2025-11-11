using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationConstants
{
    public static class PolicePortalConstants
    {
        public static class PolicePortal
        {
            public const int report_type_id = 4001;
            public const int uploaded_document_status_id = 5501;
            public const int nationality_id = 1006;

            public static class RequestType
            {
                public const int report_type_id = 4001;
                public const string report_type_normal = "NRML";
                public const string report_type_urgent = "URGNT";
            }

            public static class UploadDocumentStatus
            {
                public const int Upload_Document_Status_id = 5501;
                public const string PENDING = "PNDNG";
                public const string UPLOADED = "UPLOD";
                public const string INCORRECT = "INCRT";
                public const string REUPLOADED = "REUPL";
            }
        }

        public static class Policeportalsearch
        {
            public const string APPLICANT_NAME = "applicantName";
            public const string APPLICANT_PASSPORT_NO = "applicantPassportNo";
            public const string APPLICANT_DATE_OF_BIRTH = "applicantDateOfBirth";
            public const string NATIONALITY_VALUE = "nationalityDescription";
            public const string UPLOADED_DOCUMENT_STATUS_VALUE = "documentStatusDescription";
        }
    }
}
