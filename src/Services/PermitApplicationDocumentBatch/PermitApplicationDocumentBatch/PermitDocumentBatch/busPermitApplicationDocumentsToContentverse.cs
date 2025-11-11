using Galaxy.Common;
using System.Runtime.Serialization;

namespace PermitApplicationDocumentBatch.PermitDocumentBatch
{
    [DataContract]
    [Serializable]
    public class cdoPermitApplicationDocumentDetailsToContentverse
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_ID")]
        public int permit_category_id {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_VALUE")]
        public string permit_category_value {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_DESCRIPTION")]
        public string permit_category_description {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_APPLICANT_NAME")]
        public string primary_applicant_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_APPLICANT_PASSPORT_NO")]
        public string primary_applicant_passport_no {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_DOCUMENT_ID")]
        public long application_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_ID")]
        public int document_type_id {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_VALUE")]
        public string document_type_value {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_DESCRIPTION")]
        public string document_type_description {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_ID")]
        public int document_for_id {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_VALUE")]
        public string document_for_value {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_DOCUMENT_DETAIL_ID")]
        public long application_document_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_REF_NO")]
        public string document_ref_no {  get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID")]
        public long document_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_NAME")]
        public string document_file_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FILE_CONTENT")]
        public string file_content { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTENTVERSE_DOCUMENT_TYPE_ID")]
        public long contentverse_document_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTENTVERSE_DOCUMENT_TYPE_NAME")]
        public string contentverse_document_type_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTENTVERSE_FOLDER_ID")]
        public string contentverse_folder_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTENTVERSE_DOCUMENT_REF_NO")]
        public string contentverse_document_ref_no { get; set; }

    }

    [DataContract]
    [Serializable]
    public class busPermitApplicationDocumentDetailsToContentverse
    {
        public busPermitApplicationDocumentDetailsToContentverse ()
        {
            idoBase = new cdoPermitApplicationDocumentDetailsToContentverse();
        }
        [DataMember]
        public cdoPermitApplicationDocumentDetailsToContentverse idoBase { get; set; }
    }
}
