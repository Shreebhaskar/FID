using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_INDIVIDUAL_USER")]
    public class doIndividualUser : doBase
    {
        private long? _photo_file_id;
        [DataMember]
        [ITGColumn(ColumnName = "INDIVIDUAL_USER_ID", IsPrimary = true, IsIdentity = true)]
        public long individual_user_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FIRST_NAME")]
        public string first_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MIDDLE_NAME")]
        public string middle_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LAST_NAME")]
        public string last_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEW_EMAIL_ID")]
        public string new_email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VERIFIED_EMAIL_ID")]
        public string verified_email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEW_MOBILE_NO")]
        public string new_mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VERIFIED_MOBILE_NO")]
        public string verified_mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PASSWORD")]
        public string password { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PASSWORD_LAST_CHANGED_DATE")]
        public DateTime? password_last_changed_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHANGE_PASSWORD")]
        public string change_password { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTP")]
        public long otp { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTP_SENT_DATETIME")]
        public DateTime? otp_sent_datetime { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTP_VERIFIED")]
        public string otp_verified { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_LOCKED")]
        public string is_locked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RETRY_PASSWORD_COUNT")]
        public int retry_password_count { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "URL_SENT_DATETIME")]
        public DateTime? url_sent_datetime { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_LOGIN_DATETIME")]
        public DateTime? current_login_datetime { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LAST_LOGIN_DATETIME")]
        public DateTime? last_login_datetime { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_ENABLED")]
        public string two_fa_enabled { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_MODE_ID")]
        public int two_fa_mode_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_MODE_VALUE")]
        public string two_fa_mode_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_EMAIL_ID")]
        public string two_fa_email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_MOBILE_NO")]
        public string two_fa_mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_PASSCODE")]
        public string two_fa_passcode { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TWO_FA_VERIFIED_FLAG")]
        public string two_fa_verified_flag { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TERMS_CONDITION_ACCEPTED")]
        public string terms_condition_accepted { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [ITGIgnoreProto]
        [DataMember]
        [ITGColumn(ColumnName = "PHOTO_FILE_ID")]
        public long? photo_file_id
        {
            get { return _photo_file_id; }
            set
            {
                if (value == 0)
                {
                    _photo_file_id = null;
                }
                else
                {
                    _photo_file_id = value;
                }
            }
        }

    }
}
