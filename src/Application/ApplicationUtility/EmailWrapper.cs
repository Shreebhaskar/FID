using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;

namespace ApplicationUtility
{
    public static class EmailWrapper
    {
        public static cdoCommunicationTracking SendEmail(string toEmailId, List<string> alstParameters, string template, UserInfo aUserInfo,
           List<string> alstAttachments = null, string aToCCEmailId = "")
        {
            cdoCommunicationTracking comTrack = null;
            string client_code = string.Empty;

            if (!string.IsNullOrEmpty(DBInfo.iDBInfo.istrClientCode))
                client_code = DBInfo.iDBInfo.istrClientCode;
            else if (!string.IsNullOrEmpty(DBInfo.iDBInfo.appClientCode))
                client_code = DBInfo.iDBInfo.appClientCode;

            if (aUserInfo != null)
            {
                DBInfo.iDBInfo.iUserInfo = aUserInfo;
                DBInfo.iDBInfo.iUserInfo.referenceID = 0;
                DBInfo.iDBInfo.appClientCode = client_code;
            }

            try
            {
                if (!string.IsNullOrEmpty(toEmailId))
                {
                    ITGEmailInfo info = new ITGEmailInfo();
                    info.parameters = new List<string>();
                    info.to_list = toEmailId;
                    info.cc_list = aToCCEmailId;    
                    info.parameters = alstParameters;
                    info.email_template_id = ApplicationConstants.EmailTemplatesConstants.EmailTemplate_Id;
                    info.email_template_value = template;
                    info.attachmentFileNames = alstAttachments;
                    DBInfo.iDBInfo.iUserInfo = aUserInfo;
                    comTrack = ITGEmailCommunication.Instance.SendEmail(info);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return comTrack;
        }

        public static void SendEmailAsync(string toEmailId, List<string> alstParameters, string template, UserInfo aUserInfo,
           List<string> alstAttachments = null, string aToCCEmailId = "")
        {
            string client_code = string.Empty;

            if (!string.IsNullOrEmpty(DBInfo.iDBInfo.istrClientCode))
                client_code = DBInfo.iDBInfo.istrClientCode;
            else if (!string.IsNullOrEmpty(DBInfo.iDBInfo.appClientCode))
                client_code = DBInfo.iDBInfo.appClientCode;

            if (aUserInfo != null)
            {
                DBInfo.iDBInfo.iUserInfo = aUserInfo;
                DBInfo.iDBInfo.iUserInfo.referenceID = 0;
                DBInfo.iDBInfo.appClientCode = client_code;
            }

            try
            {
                if (!string.IsNullOrEmpty(toEmailId))
                {
                    ITGEmailInfo info = new ITGEmailInfo();
                    info.parameters = new List<string>();
                    info.to_list = toEmailId;
                    info.cc_list = aToCCEmailId;
                    info.parameters = alstParameters;
                    info.email_template_id = ApplicationConstants.EmailTemplatesConstants.EmailTemplate_Id;
                    info.email_template_value = template;
                    info.attachmentFileNames = alstAttachments;
                    DBInfo.iDBInfo.iUserInfo = aUserInfo;
                    ITGEmailCommunication.Instance.SendEmailAsync(info);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        public static void AddDelimiter(ref string str1, string str2)
        {
            if (!string.IsNullOrWhiteSpace(str2))
            {
                str1 += (!string.IsNullOrWhiteSpace(str1) ? ";" : "") + str2;
            }
        }
    }
}
