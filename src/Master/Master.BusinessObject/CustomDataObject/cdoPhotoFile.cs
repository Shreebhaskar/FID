using ApplicationUtility;
using Galaxy.Common;
using System.Runtime.Serialization;


namespace Master.BusinessObject
{
    [DataContract]
    [Serializable]
    public class cdoPhotoFile : doPhotoFile
    {
        public cdoPhotoFile()
        {

        }

        [DataMember]
        public string uploaded_by_fullname { get; set; }

        [DataMember]
        public string base64_file_content { get; set; }

        [ITGIgnoreProto]
        [DataMember]
        public byte[] byte_file_content { get; set; }

        [DataMember]
        public string previous_photo_file_name { get; set; }

        [DataMember]
        public string is_new_file { get; set; }

        private string _get_actual_file_type { get; set; }

        [ITGIgnoreProto]
        [DataMember]
        public string get_actual_file_type
        {
            get
            {
                if (!string.IsNullOrEmpty(file_type))
                {
                    if (file_type.Contains("/"))
                    {
                        _get_actual_file_type = file_type;
                    }
                    else if (FileWrapper.image_extensions.Contains(file_type.ToUpperInvariant()))
                    {
                        _get_actual_file_type = FileWrapper.file_type_image + file_type;
                    }
                    else if (FileWrapper.application_extensions.Contains(file_type.ToUpperInvariant()))
                    {
                        _get_actual_file_type = FileWrapper.file_type_application + file_type;
                    }
                    else if (FileWrapper.excel_extensions.Contains(file_type.ToUpperInvariant()))
                    {
                        _get_actual_file_type = FileWrapper.file_type_excel + file_type;
                    }
                    else
                    {
                        _get_actual_file_type = file_type;
                    }
                }
                else
                {
                    _get_actual_file_type = file_type;
                }

                return _get_actual_file_type;
            }
        }



    }
}
