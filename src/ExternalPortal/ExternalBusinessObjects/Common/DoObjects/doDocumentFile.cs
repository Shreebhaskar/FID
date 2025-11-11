using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_DOCUMENT_FILE")]
   public class doDocumentFile : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID", IsPrimary = true, IsIdentity = true)]
        public long document_file_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_TYPE_ID")]
        public int reference_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_TYPE_VALUE")]
        public string reference_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIVE_PATH")]
        public string relative_path  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FILE_CONTENT")]
        public string file_content  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_SIZE")]
        public string document_size  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_TYPE")]
        public string document_type  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DOCUMENT_FILE_NAME")]
        public string document_file_name  {get;set;} 
 
    } 
} 
