using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using EmployerEntityService;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.BaseServices;
using Galaxy.Common;
using Galaxy.DBUtility;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
  
    [DataContract]
    [Serializable]
    public class blUserMessage : blBase
    {
        public blUserMessage(busUserMessage abusUserMessage) : base(abusUserMessage)
        {
            ibusUserMessage = abusUserMessage;
            iDLBase = new dlBase(abusUserMessage.idoBase);
        }

        [DataMember]
        public busUserMessage ibusUserMessage { get; private set; }

        #region Messages

        public busUserMessageSearch GetMobileMessageSearch(string astrUSerId)
        {
            busUserMessageSearch lbusUserMessageSearch = new busUserMessageSearch();
            try
            {
                if (astrUSerId.IsNullOrEmpty())
                    lbusUserMessageSearch.user_id = astrUSerId;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw new FaultException(ex.Message);
            }
            return lbusUserMessageSearch;
        }

        public busUserMessage GetAllReceivedMessages(string astrUSerId)
        {
            busSearchResult<busUserMessage> result = new busSearchResult<busUserMessage>();
            try
            {
                if (astrUSerId.IsNullOrEmpty())
                {
                    astrUSerId = astrUSerId.TrimStart().TrimEnd();
                    busUserMessageSearch lbusUserMessageSearch = new busUserMessageSearch();
                    ibusUserMessage.ilstTodaysMessages = new List<busUserMessage>();
                    ibusUserMessage.ilstYesterdayMessages = new List<busUserMessage>();
                    ibusUserMessage.ilstOlderMessages = new List<busUserMessage>();
                    DateTime idtToday = DateTime.Today; DateTime idtYesterday = DateTime.Today.AddDays(-1);

                    string istrRequestCount = AdminWrapper.GetMetadataValueBasedOnMetadataName(MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Message_Config_Const, MessageConstant.Message.TotalMessageCountToSHow_MetadataName);
                    int iintRequestCount = 50;
                    if (!string.IsNullOrEmpty(istrRequestCount))
                        iintRequestCount = Convert.ToInt32(istrRequestCount);

                    lbusUserMessageSearch.OrderByColumnName = "MM.USER_MESSAGE_ID";
                    lbusUserMessageSearch.PageNumber = 1;
                    lbusUserMessageSearch.PageSize = iintRequestCount;
                    lbusUserMessageSearch.Ascending = false;
                    lbusUserMessageSearch.message_type_value = MessageConstant.Message.Message_Type_Receive;
                    lbusUserMessageSearch.delivery_status_value = MessageConstant.Message.Message_Delivery_Status_Received;
                    lbusUserMessageSearch.user_id = astrUSerId;

                    busSearchResult<cdoUserMessage> lstcdoUserMessage = blBase.SearchByPage<cdoUserMessage, busUserMessageSearch>(lbusUserMessageSearch);

                    if (lstcdoUserMessage != null && lstcdoUserMessage.SearchResult != null && lstcdoUserMessage.SearchResult.Count > 0)
                    {
                        ibusUserMessage.idoBase.total_messages_count = lstcdoUserMessage.TotalCount;
                        foreach (cdoUserMessage lcdoUserMessage in lstcdoUserMessage.SearchResult)
                        {
                            busUserMessage lbusUserMessage = new busUserMessage();
                            lbusUserMessage.idoBase = lcdoUserMessage;
                            if (lcdoUserMessage.send_or_recieve_date < idtYesterday)
                                ibusUserMessage.ilstOlderMessages.Add(lbusUserMessage);
                            else if (lcdoUserMessage.send_or_recieve_date >= idtYesterday && lcdoUserMessage.send_or_recieve_date < idtToday)
                                ibusUserMessage.ilstYesterdayMessages.Add(lbusUserMessage);
                            else if (lcdoUserMessage.send_or_recieve_date >= idtToday)
                                ibusUserMessage.ilstTodaysMessages.Add(lbusUserMessage);
                        }
                        ibusUserMessage.idoBase.total_unread_messages_count = lstcdoUserMessage.SearchResult.Where(obj => obj.message_status_value == "UNRED").Count();
                    }
                    else
                        ibusUserMessage.idoBase.total_unread_messages_count = 0;
                }
            }
            catch (Exception ex)
            { throw ex; }
            return ibusUserMessage;
        }


        public busUserMessage GetAllSentMessages(string astrUSerId)
        {
            busSearchResult<busUserMessage> result = new busSearchResult<busUserMessage>();
            try
            {
                if (astrUSerId.IsNullOrEmpty())
                {
                    astrUSerId = astrUSerId.TrimStart().TrimEnd();
                    busUserMessageSearch lbusUserMessageSearch = new busUserMessageSearch();
                    ibusUserMessage.ilstTodaysMessages = new List<busUserMessage>();
                    ibusUserMessage.ilstYesterdayMessages = new List<busUserMessage>();
                    ibusUserMessage.ilstOlderMessages = new List<busUserMessage>();
                    DateTime idtToday = DateTime.Today; DateTime idtYesterday = DateTime.Today.AddDays(-1);

                    string istrRequestCount = AdminWrapper.GetMetadataValueBasedOnMetadataName(MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Message_Config_Const, MessageConstant.Message.TotalMessageCountToSHow_MetadataName);
                    int iintRequestCount = 50;
                    if (!string.IsNullOrEmpty(istrRequestCount))
                        iintRequestCount = Convert.ToInt32(istrRequestCount);

                    lbusUserMessageSearch.OrderByColumnName = "MM.MOBILE_MESSAGE_ID";
                    lbusUserMessageSearch.PageNumber = 1;
                    lbusUserMessageSearch.PageSize = iintRequestCount;
                    lbusUserMessageSearch.Ascending = false;
                    lbusUserMessageSearch.message_type_value = MessageConstant.Message.Message_Type_Send;
                    lbusUserMessageSearch.delivery_status_value = MessageConstant.Message.Message_Delivery_Status_Sent;
                    lbusUserMessageSearch.user_id = astrUSerId;

                    BaseService lbaseService = new BaseService();
                    busSearchResult<cdoUserMessage> lstcdoUserMessage = lbaseService.SearchByPage<cdoUserMessage, busUserMessageSearch>(lbusUserMessageSearch);

                    if (lstcdoUserMessage != null && lstcdoUserMessage.SearchResult != null && lstcdoUserMessage.SearchResult.Count > 0)
                    {
                        foreach (cdoUserMessage lcdoUserMessage in lstcdoUserMessage.SearchResult)
                        {
                            busUserMessage lbusUserMessage = new busUserMessage();
                            lbusUserMessage.idoBase = lcdoUserMessage;

                            if (lcdoUserMessage.send_or_recieve_date < idtYesterday)
                                lbusUserMessage.ilstOlderMessages.Add(lbusUserMessage);
                            else if (lcdoUserMessage.send_or_recieve_date >= idtYesterday && lcdoUserMessage.send_or_recieve_date < idtToday)
                                lbusUserMessage.ilstYesterdayMessages.Add(lbusUserMessage);
                            else if (lcdoUserMessage.send_or_recieve_date >= idtToday)
                                lbusUserMessage.ilstTodaysMessages.Add(lbusUserMessage);
                        }
                    }
                    ibusUserMessage.idoBase.total_unread_messages_count = GetTotalUnreadMessagesCount(astrUSerId);
                }

            }
            catch (Exception ex)
            { throw ex; }
            return ibusUserMessage;
        }
        public static long GetTotalUnreadMessagesCount(string astrUSerId)
        {
            long alngUnreadMessagesCount = 0;
            try
            {
                if (!string.IsNullOrEmpty(astrUSerId))
                {
                    astrUSerId = astrUSerId.TrimStart().TrimEnd();
                    List<cdoUserMessage> lstcdoUserMessage = new List<cdoUserMessage>();

                    lstcdoUserMessage = dlBase.Select<cdoUserMessage>(new string[] { "USER_ID", "MESSAGE_TYPE_VALUE", "MESSAGE_STATUS_VALUE" }, new string[] { "=", "=", "=" }, new object[] { astrUSerId, MessageConstant.Message.Message_Type_Receive, MessageConstant.Message.Message_Status_Unread });

                    if (lstcdoUserMessage != null && lstcdoUserMessage.Count > 0)
                        alngUnreadMessagesCount = lstcdoUserMessage.Count;
                }
                return alngUnreadMessagesCount;
            }
            catch (Exception ex)
            {
                return alngUnreadMessagesCount;
            }
            return alngUnreadMessagesCount;
        }
        public void CreateNewContact()
        {
            try
            {
                ibusUserMessage.idoBase.message_type_value = MessageConstant.Message.Message_Type_Send;
                ibusUserMessage.idoBase.message_status_value = MessageConstant.Message.Message_Status_Read;
                ibusUserMessage.idoBase.delivery_status_value = MessageConstant.Message.Message_Delivery_Status_New;
                //ibusUserMessage.ilstCategory = GetCodeValuesFromPromis(1206);
                //ibusUserMessage.ilstTransaction = GetCodeValuesFromPromis(1208);
                //ibusUserMessage.ilstReason = GetCodeValuesFromPromis(1210);

                //if (ibusUserMessage.ilstCategory != null && ibusUserMessage.ilstCategory.Count > 0)
                //{
                //    ibusUserMessage.ilstCategory = GetConfiguredPROMISConfigValues(ibusUserMessage.ilstCategory, MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Configured_CategoryConfig_Const, MessageConstant.Message.Category_MetadataName);
                //}

                //if (ibusUserMessage.ilstTransaction != null && ibusUserMessage.ilstTransaction.Count > 0)
                //{
                //    ibusUserMessage.ilstTransaction = GetConfiguredPROMISConfigValues(ibusMobileMessage.ilstTransaction, Constants.Messages.Message_Configuration_Id, Constants.Messages.Configured_TransactionConfig_Const, Constants.Messages.TransactionType_MetadataName);
                //}

                //if (ibusMobileMessage.ilstReason != null && ibusMobileMessage.ilstReason.Count > 0)
                //{
                //    ibusMobileMessage.ilstReason = GetConfiguredPROMISConfigValues(ibusMobileMessage.ilstReason, Constants.Messages.Message_Configuration_Id, Constants.Messages.Configured_ReasonConfig_Const, Constants.Messages.ReasonValue_MetadataName);
                //}

                string istrBodyMaxCharacter = AdminWrapper.GetMetadataValueBasedOnMetadataName(MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Message_Config_Const, MessageConstant.Message.BodyMaxCharacterSize_MetadataName);
                int iintBodyMaxCharacter = 1500;
                if (!string.IsNullOrEmpty(istrBodyMaxCharacter))
                    ibusUserMessage.idoBase.body_max_character_size = Convert.ToInt32(istrBodyMaxCharacter);
                else
                    ibusUserMessage.idoBase.body_max_character_size = iintBodyMaxCharacter;
            }
            catch (Exception ex)
            { throw ex; }
        }
        
        public void OpenUserMessage()
        {
            try
            {
                if (ibusUserMessage != null && ibusUserMessage.idoBase != null && ibusUserMessage.idoBase.user_meassage_id > 0)
                {
                    blBase lblBaseOpen = new blBase(ibusUserMessage);
                    lblBaseOpen.Open();
                    lblBaseOpen.iDLBase.UpdateConfigValueDescription();

                    if (string.Equals(ibusUserMessage.idoBase.message_type_value, MessageConstant.Message.Message_Type_Send))
                    {
                    //    ibusUserMessage.ilstCategory = GetCodeValuesFromPromis(1206);
                    //    ibusUserMessage.ilstTransaction = GetCodeValuesFromPromis(1208);
                    //    ibusUserMessage.ilstReason = GetCodeValuesFromPromis(1210);

                        //if (ibusUserMessage.ilstCategory != null && ibusUserMessage.ilstCategory.Count > 0)
                        //{
                        //    ibusUserMessage.ilstCategory = GetConfiguredPROMISConfigValues(ibusUserMessage.ilstCategory, MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Configured_CategoryConfig_Const, MessageConstant.Message.Category_MetadataName);
                        //}

                        //if (ibusUserMessage.ilstTransaction != null && ibusUserMessage.ilstTransaction.Count > 0)
                        //{
                        //ibusUserMessage.ilstTransaction = GetConfiguredPROMISConfigValues(ibusUserMessage.ilstTransaction, MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Configured_TransactionConfig_Const, MessageConstant.Message.TransactionType_MetadataName);
                        //}

                        //if (ibusUserMessage.ilstReason != null && ibusUserMessage.ilstReason.Count > 0)
                        //{
                        //ibusUserMessage.ilstReason = GetConfiguredPROMISConfigValues(ibusUserMessage.ilstReason, MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Configured_ReasonConfig_Const, MessageConstant.Message.ReasonValue_MetadataName);
                        //}
                    }

                    long iintBodyMaxCharacter = 1500;
                    string istrBodyMaxCharacter = AdminWrapper.GetMetadataValueBasedOnMetadataName(MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Message_Config_Const, MessageConstant.Message.BodyMaxCharacterSize_MetadataName);

                    long.TryParse(istrBodyMaxCharacter, out iintBodyMaxCharacter);
                    ibusUserMessage.idoBase.body_max_character_size = iintBodyMaxCharacter;

                    if (!string.IsNullOrEmpty(ibusUserMessage.idoBase.user_id) &&
                        string.Equals(ibusUserMessage.idoBase.message_status_value, MessageConstant.Message.Message_Status_Unread))
                    {
                    ibusUserMessage.userInfo = new UserInfo();
                    ibusUserMessage.userInfo.userLoginID = ibusUserMessage.idoBase.user_id;
                    ibusUserMessage.idoBase.message_status_value = MessageConstant.Message.Message_Status_Read;
                        blBase lblBaseSave = new blBase(ibusUserMessage);
                        lblBaseSave.Save();
                    }
                ibusUserMessage.idoBase.total_unread_messages_count = GetTotalUnreadMessagesCount(ibusUserMessage.idoBase.user_id);
                }
            }
            catch (Exception ex)
            { throw ex; }
        }

        public void SendUserMessage()
        {
            try
            {
                if (ibusUserMessage != null && ibusUserMessage.idoBase != null)
                {
                    busEmployerContacts lbusEmployerContacts = new busEmployerContacts() { idoBase = new cdoEmployerContacts() };
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lbusEmployerContacts.idoBase.contact_mail_id = ibusUserMessage.idoBase.user_id;
                    lblEmployerContacts.OpenEmployerContactByContactMailID();                    

                    DBInfo.iDBInfo.BeginTransaction();
                    ibusUserMessage.idoBase.send_or_recieve_date = DateTime.Now;
                    ibusUserMessage.userInfo = new UserInfo();
                    ibusUserMessage.userInfo.userLoginID = ibusUserMessage.idoBase.user_id;
                    ibusUserMessage.userInfo.UserName = ibusUserMessage.idoBase.user_id;
                    blBase lblBase = new blBase(ibusUserMessage);
                    lblBase.Save();

                    if (SendMessageToInternlAdmin())
                    {
                        cdoUserMessage lcdoUserMessage = dlBase.Select<cdoUserMessage>(new string[] { "USER_MESSAGE_ID" }, new string[] { "=" }, new object[] { ibusUserMessage.idoBase.user_meassage_id }).FirstOrDefault();

                        if (lcdoUserMessage != null)
                        {
                            ibusUserMessage.idoBase.created_by = lcdoUserMessage.created_by;
                            ibusUserMessage.idoBase.created_date = lcdoUserMessage.created_date;
                            ibusUserMessage.idoBase.modified_by = lcdoUserMessage.modified_by;
                            ibusUserMessage.idoBase.modified_date = lcdoUserMessage.modified_date;
                            ibusUserMessage.idoBase.deleted_flag = lcdoUserMessage.deleted_flag;
                            ibusUserMessage.idoBase.update_seq = lcdoUserMessage.update_seq;
                            ibusUserMessage.idoBase.iOldColumnValues = lcdoUserMessage.iOldColumnValues;
                            ibusUserMessage.idoBase.idoObjState = lcdoUserMessage.idoObjState;
                        }

                        ibusUserMessage.idoBase.delivery_status_value = MessageConstant.Message.Message_Delivery_Status_Sent;
                        blBase lblBaseUpdate = new blBase(ibusUserMessage);
                        lblBaseUpdate.Save();

                        //            Thread lThread = new Thread(() => NotifyMemberonSendingMessage(lbusPerson));
                        //            lThread.IsBackground = true;
                        //            lThread.Start();
                        //        }
                        //        DBInfo.iDBInfo.EndTransaction();
                        //    }
                        //    else
                        //    {
                        //        ibusUserMessage.istrErrorCode = new List<string>();
                        //        ibusUserMessage.istrErrorCode.Add(AdminWrapper.GetMessageBasedOnMessageNo(545)); //Error occured while sending message.
                        //    }
                    }
                }
            }
            catch (Exception ex)
            {
                //DBInfo.iDBInfo.RollbackTransaction();
                //ibusUserMessage.istrErrorCode = new List<string>();
                //ibusUserMessage.istrErrorCode.Add(AdminWrapper.GetMessageBasedOnMessageNo(545)); //Error occured while sending message.
            }
        }
        //private bool NotifyMemberonSendingMessage(busPerson abusPerson)
        //{
        //    bool lblnNotificationSent = true;
        //    try
        //    {
        //        if (abusPerson != null && abusPerson.icdoPerson != null && !string.IsNullOrEmpty(abusPerson.icdoPerson.email_id))
        //            return lblnNotificationSent = SendNotificationToEmail(abusPerson);
        //        else if (abusPerson != null && abusPerson.icdoPerson != null && !string.IsNullOrEmpty(abusPerson.icdoPerson.mobile_no))
        //            return lblnNotificationSent = SendNotificationToMobileNo(abusPerson);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        lblnNotificationSent = false;
        //    }
        //    return lblnNotificationSent;
        //}
        //private bool SendNotificationToEmail(busPerson abusPerson)
        //{
        //    bool IsEmailSent = false;
        //    try
        //    {
        //        ITGEmailInfo info = new ITGEmailInfo();
        //        string istrccEmailId = "mobile@fnpf.com.fj";
        //        string istrConfigccEmailId = Constants.GetConfigMetaDataValue(55, Constants.Messages.MessageNotifEmailConfigCost, Constants.Messages.MessageNotifEmailCCEmailIdMetaDataname);
        //        if (abusPerson != null && abusPerson.icdoPerson != null && !string.IsNullOrEmpty(abusPerson.icdoPerson.email_id) &&
        //            ibusMobileMessage.idoBase != null && ibusMobileMessage.idoBase != null && ibusMobileMessage.idoBase.contact_ticket_id > 0)
        //        {
        //            info.to_list = abusPerson.icdoPerson.email_id;
        //            info.cc_list = istrConfigccEmailId.IsNotNullAndEmpty() ? istrConfigccEmailId : istrccEmailId;
        //            info.parameters = new List<string>();
        //            info.email_template_id = 55;
        //            info.email_template_value = Constants.Messages.Email_Template_NotificationForMemberMessages;
        //            info.parameters.Add(abusPerson.icdoPerson.full_name);
        //            info.parameters.Add(ibusMobileMessage.idoBase.contact_ticket_id.ToString());
        //            DBInfo.iDBInfo.iUserInfo = new UserInfo() { userLoginID = "admin", UserName = "admin" };
        //            cdoCommunicationTracking comTrack = ITGEmailCommunication.Instance.SendEmail(info);
        //            if (comTrack != null && comTrack.communication_tracking_id > 0 && comTrack.sent_status_value != "FAIL")
        //                return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        IsEmailSent = false;
        //    }
        //    return IsEmailSent;
        //}
        //private bool SendNotificationToMobileNo(busPerson abusPerson)
        //{
        //    bool lblnFlag = false;
        //    try
        //    {
        //        if (abusPerson != null && abusPerson.icdoPerson != null && !string.IsNullOrEmpty(abusPerson.icdoPerson.mobile_no) &&
        //            ibusUserMessage.idoBase != null && ibusUserMessage.idoBase != null )//&& ibusUserMessage.idoBase.contact_ticket_id > 0)
        //        {
        //            Regex Phone = new Regex(@"[^\d]");
        //            abusPerson.icdoPerson.mobile_no = Phone.Replace(abusPerson.icdoPerson.mobile_no, "");
        //            if (!string.IsNullOrEmpty(abusPerson.icdoPerson.mobile_no) && abusPerson.icdoPerson.mobile_no.Length > 7)
        //                abusPerson.icdoPerson.mobile_no = abusPerson.icdoPerson.mobile_no.Substring(abusPerson.icdoPerson.mobile_no.Length - 7);

        //            SMSWrapper lSMSWrapper = new SMSWrapper();
        //            string istrSMSText = string.Empty;
        //            string istrMsg = Constants.GetMessageBasedOnMessageNo(547);
        //            istrSMSText = string.Format(istrMsg, abusPerson.icdoPerson.full_name, ibusMobileMessage.idoBase.contact_ticket_id.ToString());

        //            string istrOutput = lSMSWrapper.SendSMS(abusPerson.icdoPerson.mobile_no, istrSMSText);
        //            if (!string.IsNullOrEmpty(istrOutput))
        //                return true;
        //        }
        //        return lblnFlag;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        return false;
        //    }
        //}
        public bool SendMessageToInternlAdmin()
        {
            bool IsMsgSendToAdminPortal = false;
            try
            {
                if (ibusUserMessage != null && ibusUserMessage.idoBase != null && ibusUserMessage.idoBase.user_meassage_id > 0)
                {
                    busAdminMessages lbusAdminMessage = new busAdminMessages();
                    lbusAdminMessage.idoBase.send_to_type_value = MessageConstant.Message.Message_Send_To_SpecificMember;
                    lbusAdminMessage.idoBase.message_type_value = MessageConstant.Message.Message_Type_Receive;
                    lbusAdminMessage.idoBase.send_or_recieve_date = DateTime.Now;
                    lbusAdminMessage.idoBase.category_id = ibusUserMessage.idoBase.category_id;
                    lbusAdminMessage.idoBase.category_value = ibusUserMessage.idoBase.category_value;
                    lbusAdminMessage.idoBase.message_content = ibusUserMessage.idoBase.message_content;
                    lbusAdminMessage.idoBase.message_status_value = MessageConstant.Message.Message_Status_Unread;
                    lbusAdminMessage.idoBase.delivery_status_value = MessageConstant.Message.Message_Delivery_Status_Received;

                    lbusAdminMessage.userInfo = new UserInfo();
                    lbusAdminMessage.userInfo = ibusUserMessage.userInfo;
                    blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessage);
                    lblAdminMessage.SaveMobileAdminMessage(ibusUserMessage);

                    if (lbusAdminMessage != null && lbusAdminMessage.idoBase != null && lbusAdminMessage.idoBase.admin_message_id > 0)
                        return IsMsgSendToAdminPortal = true;
                }
                return IsMsgSendToAdminPortal;
            }
            catch (Exception ex)
            {
                return IsMsgSendToAdminPortal;
            }
        }

        public long GetUnreadMessagesTotalCount(string astrUserId)
        {
            long lngUnreadCount = 0;
            try
            {
                if (astrUserId.IsNullOrEmpty())
                {
                    astrUserId = astrUserId.TrimStart().TrimEnd();
                    List<cdoUserMessage> lstcdoMobileMessage = dlBase.Select<cdoUserMessage>(new string[] { "USER_ID", "MESSAGE_TYPE_VALUE", "MESSAGE_STATUS_VALUE" },
new string[] { "=", "=", "=" }, new object[] { astrUserId, MessageConstant.Message.Message_Type_Receive, MessageConstant.Message.Message_Status_Unread }).ToList();

                    if (lstcdoMobileMessage.IsNullOrEmpty() && lstcdoMobileMessage.Count > 0)
                        lngUnreadCount = lstcdoMobileMessage.Count;
                }
            }
            catch (Exception ex)
            { return lngUnreadCount; }
            return lngUnreadCount;
        }
        #endregion
    }
}
