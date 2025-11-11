
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using ApplicationEntity;

namespace InternalCorrespondenceService
{

    public class InternalCorrespondenceService : CorrespondenceServiceEntity.CorrespondenceService.CorrespondenceServiceBase
    {
        public InternalCorrespondenceService(IHttpContextAccessor Context)
        {
            Context.HttpContext.GetJWT();
        }

        #region  Admin Messages

        public override Task<entDDLData> GetMessageInitialDataForAdmin(Empty request, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = MessageConstant.Message.Message_Type_Id + "," + MessageConstant.Message.Message_Category_Id
                    + "," + MessageConstant.Message.Message_Status_Id + "," + MessageConstant.Message.Delivery_Status_Id + "," + MessageConstant.Message.Send_To_Type_id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMessageType", MessageConstant.Message.Message_Type_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMessageCategory", MessageConstant.Message.Message_Category_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMessageStatus", MessageConstant.Message.Message_Status_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMessageDeliveryStatus", MessageConstant.Message.Delivery_Status_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLMessageSendtoType", MessageConstant.Message.Send_To_Type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        public override Task<entAdminMessageSearch> GetMessageSearch(Empty aEmpty, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
               
                busAdminMessageSearch lbusAdminMessageSearch = new busAdminMessageSearch();
                return Task.FromResult(lbusAdminMessageSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessageResult> GetAllSendMessages(ApplicationEntity.entAdminMessageSearch aentAdminMessageSearch, ServerCallContext context)
        {
            busSearchResultSet<busAdminMessageSearchSet> lstSearchSet = new busSearchResultSet<busAdminMessageSearchSet>();
            busAdminMessageSearch lbusAdminMessageSearch = new busAdminMessageSearch();
            busAdminMessageResult lbusAdminMessageResult = new busAdminMessageResult();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {

               
                lbusAdminMessageSearch.GetBus(aentAdminMessageSearch);

                blAdminMessage lblAdminMessage = new blAdminMessage(new busAdminMessages());
                lstSearchSet = lblAdminMessage.GetAllSendMessages(lbusAdminMessageSearch);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusAdminMessageResult.GetProto(lstSearchSet));
        }

        public override Task<entAdminMessage> OpenSentMessage(entLongData aLongData, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessage = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                
                if (aLongData != null && aLongData.Data > 0)
                {
                    lbusAdminMessage.idoBase.admin_message_id = aLongData.Data;
                    blAdminMessage lblMobileAdminMessage = new blAdminMessage(lbusAdminMessage);
                   lblMobileAdminMessage.OpenSentMessage();
                }
                return Task.FromResult(lbusAdminMessage.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessage> CreateNewMessage(Empty aEmpty, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessages = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                
                blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessages);
                lblAdminMessage.CreateNewMessage();
                return Task.FromResult(lbusAdminMessages.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessage> CreateNewMessageForReply(entStringData aStringData, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessage = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                
                if (aStringData != null && aStringData.Data != null)
                {
                    lbusAdminMessage.idoBase.user_id = aStringData.Data;
                    blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessage);
                    lblAdminMessage.CreateNewMessageForReply();
                }

                return Task.FromResult(lbusAdminMessage.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessage> ValidateMemberFNPFNo(entAdminMessage aentAdminMessage, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessage = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
               
                lbusAdminMessage.GetBus(aentAdminMessage);
                blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessage);
                lblAdminMessage.ValidateMemberFNPFNo();
                return Task.FromResult(lbusAdminMessage.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessage> SendMessageToMember(entAdminMessage aentAdminMessage, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessages = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                
                lbusAdminMessages.GetBus(aentAdminMessage);
                blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessages);
               lblAdminMessage.SendMessageToMember();
                return Task.FromResult(lbusAdminMessages.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessageResult> GetAllReceivedMessagesForAdmin(entAdminMessageSearch aentAdminMessageSearch, ServerCallContext context)
        {
            busSearchResultSet<busAdminMessageSearchSet> lstSearchResult = new busSearchResultSet<busAdminMessageSearchSet>();
            busAdminMessageSearch lbusAdminMessageSearch = new busAdminMessageSearch();
            busAdminMessageResult lbusAdminMessageResult = new busAdminMessageResult();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                
                lbusAdminMessageSearch.GetBus(aentAdminMessageSearch);
                blAdminMessage lblAdminMessage = new blAdminMessage(new busAdminMessages());
                lstSearchResult = lblAdminMessage.GetAllReceivedMessages(lbusAdminMessageSearch);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lbusAdminMessageResult.GetProto(lstSearchResult));
        }

        public override Task<entAdminMessage> OpenReceivedMessage(entLongData aLongData, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessages = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
               
                if (aLongData != null && aLongData.Data > 0)
                {
                    lbusAdminMessages.idoBase.admin_message_id = aLongData.Data;
                    blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessages);
                     lblAdminMessage.OpenReceivedMessage();
                }
                return Task.FromResult(lbusAdminMessages.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entAdminMessage> ReadReceivedMessage(entAdminMessage aentAdminMessage, ServerCallContext context)
        {
            busAdminMessages lbusAdminMessage = new busAdminMessages();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
               
                lbusAdminMessage.GetBus(aentAdminMessage);
                blAdminMessage lblAdminMessage = new blAdminMessage(lbusAdminMessage);
                lblAdminMessage.ReadReceivedMessage();
                return Task.FromResult(lbusAdminMessage.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        public override Task<entLongData> GetCountforUnreadMessages(Empty empty, ServerCallContext context)
        {
            entLongData lLongData = new entLongData();
            try
            {
                lLongData.Data = ApplicationWrapper.GetCountforUnreadMessages();
                return Task.FromResult(lLongData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

    }
}
