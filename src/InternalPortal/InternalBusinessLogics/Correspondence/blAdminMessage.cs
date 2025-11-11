using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
   
    [DataContract]
    [Serializable]
    public class blAdminMessage : blBase
    {
        public blAdminMessage(busAdminMessages abusAdminMessages) : base(abusAdminMessages)
        {
            ibusAdminMessages = abusAdminMessages;
            iDLBase = new dlBase(abusAdminMessages.idoBase);
        }

        [DataMember]
        public busAdminMessages ibusAdminMessages { get; private set; }
        public busSearchResultSet<busAdminMessageSearchSet> GetAllSendMessages(busAdminMessageSearch abusAdminMessageSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusAdminMessageSearch.istrSortColumn) && !string.IsNullOrWhiteSpace(abusAdminMessageSearch.istrSortColumn))
                {
                    abusAdminMessageSearch.OrderByColumnName = abusAdminMessageSearch.istrSortColumn;
                    abusAdminMessageSearch.Ascending = abusAdminMessageSearch.iblSortOrder;
                }
                else
                {
                    abusAdminMessageSearch.OrderByColumnName = "MSG.SEND_OR_RECIEVE_DATE";
                    abusAdminMessageSearch.Ascending = false;
                }
                abusAdminMessageSearch.sent_from_date=ApplicationWrapper.setFromDate(abusAdminMessageSearch.sent_from_date);
                abusAdminMessageSearch.sent_to_date = ApplicationWrapper.SetToDate(abusAdminMessageSearch.sent_to_date);
                abusAdminMessageSearch.message_type_value = MessageConstant.Message.Message_Type_Send;
                return blBase.SearchResultSetByPage<busAdminMessageSearchSet, busAdminMessageSearch>(abusAdminMessageSearch);
            }
            catch (Exception ex) { throw ex; }
        }

        public void OpenSentMessage()
        {
            if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null &&
                 ibusAdminMessages.idoBase.admin_message_id > 0)
            {
                Open();
                iDLBase.UpdateConfigValueDescription();
                ibusAdminMessages.idoBase.body_max_character_size = LoadMaxBodyContent();
                LoadMessageSenderList();
            }
        }

        public int LoadMaxBodyContent()
        {
            int iintMaxContent = 1000;
            try
            {
                string istrBodyMaxCharacter = AdminWrapper.GetMetadataValueBasedOnMetadataName(MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Message_Config_Const, MessageConstant.Message.BodyMaxCharacterSize_MetadataName);
                int.TryParse(istrBodyMaxCharacter, out iintMaxContent);
                return iintMaxContent;
            }
            catch (Exception ex)
            {
                return iintMaxContent;
            }
        }
        public void LoadMessageSenderList()
        {
            try
            {
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null && ibusAdminMessages.idoBase.admin_message_id > 0 &&
                    string.Equals(ibusAdminMessages.idoBase.send_to_type_value, MessageConstant.Message.Send_To_Specific_User))
                {
                    if (ibusAdminMessages.ibusUserAdminMessage == null)
                        ibusAdminMessages.ibusUserAdminMessage = new busUserAdminMessage();

                    ibusAdminMessages.ibusUserAdminMessage = dlBase.Select<busUserAdminMessage>(new string[] { "ADMIN_MESSAGE_ID" },
                        new string[] { "=" }, new object[] { ibusAdminMessages.idoBase.admin_message_id }).FirstOrDefault();

                    if (ibusAdminMessages.ibusUserAdminMessage.idoBase.user_meassage_id > 0)
                    {
                        cdoUserMessage lcdoUserMessage = dlBase.Select<cdoUserMessage>(new string[] { "USER_MESSAGE_ID" },
                        new string[] { "=" }, new object[] { ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id }).FirstOrDefault();

                        //if (lcdoUserMessage != null && lcdoUserMessage.user_meassage_id > 0)
                        //{
                        //    ibusAdminMessages.ibusUserAdminMessage.idoBase.contact_ticket_id = lcdoMobileMessage.contact_ticket_id > 0 ? lcdoMobileMessage.contact_ticket_id : 0;
                        //    ibusMobileAdminMessage.ibusMobileAdminMessageSenderList.idoBase.contact_ticket_detail_id = lcdoMobileMessage.contact_ticket_detail_id > 0 ? lcdoMobileMessage.contact_ticket_detail_id : 0;
                        //}
                    }
                }
                else
                    ibusAdminMessages.ibusUserAdminMessage = new busUserAdminMessage();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void CreateNewMessage()
        {
            try
            {
                ibusAdminMessages.idoBase.message_type_value = MessageConstant.Message.Message_Type_Send;
                ibusAdminMessages.idoBase.message_status_value = MessageConstant.Message.Message_Status_Read;
                ibusAdminMessages.idoBase.delivery_status_value = MessageConstant.Message.Delivery_Status_New;
                iDLBase.UpdateConfigValueDescription();
                ibusAdminMessages.idoBase.body_max_character_size = LoadMaxBodyContent();
                ibusAdminMessages.ibusUserAdminMessage = new busUserAdminMessage();
            }
            catch (Exception ex) { throw ex; }
        }
        public void CreateNewMessageForReply()
        {
            try
            {
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null)
                {
                    string istrCategory = MessageConstant.Message.Reply_Message_Category_Value; string istrngCategory = string.Empty;
                    istrngCategory = AdminWrapper.GetMetadataValueBasedOnMetadataName(MessageConstant.Message.Message_Configuration_Id, MessageConstant.Message.Message_Config_Const , MessageConstant.Message.CategoryValueForReply_MetadataName);

                    ibusAdminMessages.idoBase.category_value = !string.IsNullOrEmpty(istrngCategory) ? istrngCategory : istrCategory;
                    ibusAdminMessages.idoBase.send_to_type_value = MessageConstant.Message.Send_To_Specific_User;
                    ibusAdminMessages.idoBase.message_type_value = MessageConstant.Message.Message_Type_Send;
                    ibusAdminMessages.idoBase.message_status_value =MessageConstant.Message.Message_Status_Read;
                    ibusAdminMessages.idoBase.delivery_status_value = MessageConstant.Message.Delivery_Status_New;
                    ibusAdminMessages.idoBase.body_max_character_size = LoadMaxBodyContent();
                    ibusAdminMessages.idoBase.is_reply_message = "Y";

                    ibusAdminMessages.ibusUserAdminMessage = new busUserAdminMessage();
                    ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id = ibusAdminMessages.idoBase.user_id;
                    iDLBase.UpdateConfigValueDescription();

                    if (!string.IsNullOrEmpty(Convert.ToString(ibusAdminMessages.idoBase.user_id)))
                    {
                    //    entPerson lentPerson = new entPerson();
                    //    lentPerson.fnpf_no = ibusMobileAdminMessage.idoBase.fnpf_id.Trim();
                    //    using (PersonServiceAPI lPersonServiceAPI = new PersonServiceAPI())
                    //    {
                    //        lentPerson = lPersonServiceAPI.GetPersonByFNPFNo(lentPerson.fnpf_no);
                    //    }

                    //    if (lentPerson != null && !string.IsNullOrEmpty(lentPerson.full_name))
                    //        ibusMobileAdminMessage.ibusMobileAdminMessageSenderList.idoBase.member_full_name = lentPerson.full_name;
                    }
                }
            }
            catch (Exception ex) { throw ex; }
        }   
        public void ValidateMemberFNPFNo()
        {
            ibusAdminMessages.errorMsgList = new List<uMessage>();
            try
            {
            //    if (ibusAdminMessages.ibusUserAdminMessage != null && ibusAdminMessages.ibusUserAdminMessage.idoBase != null &&
            //        !string.IsNullOrEmpty(ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id))
            //    {
            //        string istrFnpfNo = ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id.Trim();
            //        entPerson lentPerson = new entPerson();
            //        using (PersonServiceAPI lPersonServiceAPI = new PersonServiceAPI())
            //        {
            //            lentPerson = lPersonServiceAPI.GetPersonbyFnpfNoAndLegacyFNPFNo(istrFnpfNo);
            //        }

            //        if (lentPerson != null && lentPerson.person_id > 0)
            //        {
            //            cdoKioskMemberDetail lcdoKioskMemberDetail = dlBase.Select<cdoKioskMemberDetail>(new string[] { "FNPF_ID", "STATUS_VALUE" },
            //        new string[] { "=", "=" }, new object[] { istrFnpfNo, "APRVD" }).FirstOrDefault();

            //            if (lcdoKioskMemberDetail != null && lcdoKioskMemberDetail.member_detail_id > 0)
            //                ibusMobileAdminMessage.ibusMobileAdminMessageSenderList.idoBase.member_full_name = lentPerson.full_name;
            //            else
            //            {
            //                uMessage luMessage = new uMessage();
            //                luMessage.errorMsg = CommonUtility.GetMessageBasedOnMessageNo(550);
            //                ibusMobileAdminMessage.errorMsgList.Add(luMessage);
            //            }
            //        }
            //        else
            //        {
            //            uMessage luMessage = new uMessage();
            //            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(259);
            //            ibusAdminMessages.errorMsgList.Add(luMessage);
            //        }
            //    }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(259);
                ibusAdminMessages.errorMsgList.Add(luMessage);
            }
        }

        public void SendMessageToMember()
        {
            ibusAdminMessages.errorMsgList = new List<uMessage>();
            try
            {
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null)
                {
                    if (string.IsNullOrEmpty(ibusAdminMessages.idoBase.category_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(541);
                        ibusAdminMessages.errorMsgList.Add(luMessage);
                    }

                    if (string.IsNullOrEmpty(ibusAdminMessages.idoBase.send_to_type_value))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(549);
                        ibusAdminMessages.errorMsgList.Add(luMessage);
                    }

                    if (string.Equals(ibusAdminMessages.idoBase.send_to_type_value, MessageConstant.Message.Send_To_Specific_User) &&
                        ibusAdminMessages.ibusUserAdminMessage != null && ibusAdminMessages.ibusUserAdminMessage.idoBase != null &&
                        string.IsNullOrEmpty(ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(548);
                        ibusAdminMessages.errorMsgList.Add(luMessage);
                    }

                    if (string.IsNullOrEmpty(ibusAdminMessages.idoBase.message_content))
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(546);
                        ibusAdminMessages.errorMsgList.Add(luMessage);
                    }

                    if (ibusAdminMessages.errorMsgList == null || ibusAdminMessages.errorMsgList.Count == 0)
                    {
                        ibusAdminMessages.idoBase.message_type_value = MessageConstant.Message.Message_Type_Send;
                        ibusAdminMessages.idoBase.send_or_recieve_date = DateTime.Now;
                        DBInfo.iDBInfo.BeginTransaction();
                        blBase lMobileMessageBase = new blBase(ibusAdminMessages);
                        lMobileMessageBase.Save();
                        DBInfo.iDBInfo.EndTransaction();

                        if (string.Equals(ibusAdminMessages.idoBase.send_to_type_value, MessageConstant.Message.Send_To_Specific_User))
                        {
                          SendMessageToMobileApp();
                        }
                        else
                        {
                            SendMessageToAllMobileAppUsers();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex;
            }
        }
        public void SendMessageToMobileApp()
        {
            try
            {
                ValidateMemberFNPFNo();
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null &&
                    ibusAdminMessages.ibusUserAdminMessage != null &&
                    ibusAdminMessages.ibusUserAdminMessage.idoBase != null &&
                    ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id != null &&
                    (ibusAdminMessages.errorMsgList == null || ibusAdminMessages.errorMsgList.Count == 0))
                {
                    DBInfo.iDBInfo.BeginTransaction();
                    busUserMessage lbusUserMessage = new busUserMessage();
                    lbusUserMessage.idoBase.user_id = ibusAdminMessages.ibusUserAdminMessage.idoBase.user_id;
                    lbusUserMessage.idoBase.user_full_name = ibusAdminMessages.ibusUserAdminMessage.idoBase.user_full_name;
                    lbusUserMessage.idoBase.message_type_value = MessageConstant.Message.Message_Type_Receive;
                    lbusUserMessage.idoBase.send_or_recieve_date = DateTime.Now;
                    lbusUserMessage.idoBase.category_value = ibusAdminMessages.idoBase.category_value;
                    lbusUserMessage.idoBase.message_content = ibusAdminMessages.idoBase.message_content;
                    lbusUserMessage.idoBase.message_status_value = MessageConstant.Message.Message_Status_UnRead;
                    lbusUserMessage.idoBase.delivery_status_value = MessageConstant.Message.Delivery_Status_Received;
                    blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                    lblUserMessage.Save();

                    if (lbusUserMessage != null && lbusUserMessage.idoBase != null && lbusUserMessage.idoBase.user_meassage_id > 0)
                    {
                        if (string.Equals(ibusAdminMessages.idoBase.is_reply_message, "Y"))
                        {
                          //  entContactTicket lentContactTicket = new entContactTicket();
                            //lentContactTicket.contact_ticket_id = ibusMobileAdminMessage.idoBase.contact_ticket_id;
                            //lentContactTicket.user_id = DBInfo.iDBInfo.iUserInfo.userLoginID;
                            //lentContactTicket.iclbContactTicketDetails = new List<entContactTicketDetail>();

                            //entContactTicketDetail lentContactTicketDetail = new entContactTicketDetail();
                            //lentContactTicketDetail.contact_ticket_detail_id = ibusMobileAdminMessage.idoBase.contact_ticket_detail_id;
                            //lentContactTicketDetail.ilstNotes = new List<entNotes>();

                            //entNotes lentNotes = new entNotes();
                            //lentNotes.notes = lbusMobileMessage.idoBase.message_content;
                            //lentContactTicketDetail.ilstNotes.Add(lentNotes);
                            //lentContactTicket.iclbContactTicketDetails.Add(lentContactTicketDetail);

                            //using (MobileAdapterServiceAPI lMobileAdapterServiceAPI = new MobileAdapterServiceAPI())
                            //{
                            //    lentContactTicket = lMobileAdapterServiceAPI.CloseContactTicketDetail(lentContactTicket);
                            //}
                        }

                        ibusAdminMessages.idoBase.delivery_status_value = MessageConstant.Message.Delivery_Status_Sent;
                        blBase lMobileMessageBase = new blBase(ibusAdminMessages);
                        lMobileMessageBase.Save();

                        if (ibusAdminMessages.ibusUserAdminMessage == null)
                            ibusAdminMessages.ibusUserAdminMessage = new busUserAdminMessage();

                        ibusAdminMessages.ibusUserAdminMessage.idoBase.user_meassage_id = lbusUserMessage.idoBase.user_meassage_id;
                        ibusAdminMessages.ibusUserAdminMessage.idoBase.user_admin_message_id = ibusAdminMessages.idoBase.admin_message_id;
                        blUserAdminMessage lblUserAdminMessage = new blUserAdminMessage(ibusAdminMessages.ibusUserAdminMessage);
                        lblUserAdminMessage.Save();


                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(544);
                        ibusAdminMessages.infoMessge = luMessage;
                    }

                    DBInfo.iDBInfo.EndTransaction();
                }
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void SendMessageToAllMobileAppUsers()
        {
            ibusAdminMessages.errorMsgList = new List<uMessage>();
            string istrUserID = string.Empty;
            try
            {
                //AdminWrapper.SetUserInfoFromToken();
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null
                    && ibusAdminMessages.idoBase.admin_message_id > 0 && !string.IsNullOrEmpty(ibusAdminMessages.idoBase.message_content))
                {
                    if (!string.IsNullOrEmpty(ibusAdminMessages.idoBase.created_by))
                        istrUserID = ibusAdminMessages.idoBase.created_by;
                    else if (DBInfo.iDBInfo.iUserInfo != null && DBInfo.iDBInfo.iUserInfo.userLoginID != null && DBInfo.iDBInfo.iUserInfo.userLoginID != null)
                        istrUserID = DBInfo.iDBInfo.iUserInfo.userLoginID;

                    DataSet lDataSet = dlBase.SelectSP(MessageConstant.StoredProcudures.SP_SendMessageToAllMobileAppUsers,
                        new string[] { "@MOBILE_ADMIN_MESSAGE_ID", "@USER_NAME", "@CATEGORY_VALUE", "@MESSAGE_CONTENT" },
                        new object[] { ibusAdminMessages.idoBase.admin_message_id, istrUserID, ibusAdminMessages.idoBase.category_value, ibusAdminMessages.idoBase.message_content });

                    if (lDataSet != null && lDataSet.Tables.Count > 0)
                    {
                        if (lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows.Count > 0)
                            ibusAdminMessages = blBase.GetList<busAdminMessages>(lDataSet.Tables[0]).FirstOrDefault();

                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(544);
                        ibusAdminMessages.infoMessge = luMessage;
                    }
                    else
                    {
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(545);
                        ibusAdminMessages.errorMsgList.Add(luMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                uMessage luMessage = new uMessage();
                luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(545);
                ibusAdminMessages.errorMsgList.Add(luMessage);
                throw ex;
            }
        }
        public busSearchResultSet<busAdminMessageSearchSet> GetAllReceivedMessages(busAdminMessageSearch abusAdminMessageSearch)
        {
            busSearchResultSet<busAdminMessageSearchSet> lstSearchResult;
           // List<entCodeValue> lstentCodeValue = new List<entCodeValue>();
            try
            {
                //lstentCodeValue = .GetCodeValuesFromPROMIS(1206); // Category
                if (!string.IsNullOrEmpty(abusAdminMessageSearch.istrSortColumn) && !string.IsNullOrWhiteSpace(abusAdminMessageSearch.istrSortColumn))
                {
                    abusAdminMessageSearch.OrderByColumnName = abusAdminMessageSearch.istrSortColumn;
                    abusAdminMessageSearch.Ascending = abusAdminMessageSearch.iblSortOrder;
                }
                else
                {
                    abusAdminMessageSearch.OrderByColumnName = "MSG.SEND_OR_RECIEVE_DATE";
                    abusAdminMessageSearch.Ascending = false;
                }
                //abusAdminMessageSearch.received_from_date = AdminWrapper.setFromDate(abusAdminMessageSearch.received_from_date);
               // abusAdminMessageSearch.received_to_date = AdminWrapper.SetToDate(abusAdminMessageSearch.received_to_date);
                abusAdminMessageSearch.message_type_value = MessageConstant.Message.Message_Type_Receive;
                lstSearchResult = blBase.SearchResultSetByPage<busAdminMessageSearchSet, busAdminMessageSearch>(abusAdminMessageSearch);
                if (lstSearchResult.SearchResult != null && lstSearchResult.SearchResult.Count > 0)
                {
                    foreach (busAdminMessageSearchSet msgresult in lstSearchResult.SearchResult)
                    {
                    //    if (!string.IsNullOrEmpty(msgresult.category_value) && lstentCodeValue != null)
                    //        msgresult.category = lstentCodeValue.Where(codevalue => codevalue.code_value == msgresult.category_value).Select(codevalue => codevalue.description).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex) { throw ex; }
            return lstSearchResult;
        }

        public void OpenReceivedMessage()
        {
            try
            {
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null && ibusAdminMessages.idoBase.admin_message_id > 0)
                {
                    Open();
                    iDLBase.UpdateConfigValueDescription();
                    //ibusAdminMessages.idoBase.category_description = CommonUtility.GetPromisCodeDescription(Constants.myFNPFAdmin.Messages.PROMIS_Category_Id,
                    //              ibusAdminMessages.idoBase.category_value);
                    LoadMessageSenderList();
                    ibusAdminMessages.idoBase.total_unread_messages_count = ApplicationWrapper.GetCountforUnreadMessages();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       
        public void ReadReceivedMessage()
        {
            try
            {
                if (ibusAdminMessages != null && ibusAdminMessages.idoBase != null)
                {
                    ibusAdminMessages.idoBase.message_status_value = MessageConstant.Message.Message_Status_Read;
                    blBase lblBase = new blBase(ibusAdminMessages);
                    lblBase.Save();
                    lblBase.iDLBase.UpdateConfigValueDescription();

                    //ibusAdminMessages.idoBase.category_description = CommonUtility.GetPromisCodeDescription(Constants.myFNPFAdmin.Messages.PROMIS_Category_Id,
                    //              ibusAdminMessages.idoBase.category_value);
                    ibusAdminMessages.idoBase.total_unread_messages_count = ApplicationWrapper.GetCountforUnreadMessages();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
