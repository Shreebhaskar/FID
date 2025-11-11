
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.VisualBasic;
using System;
using Google.Protobuf;
using ITGAdminServiceContract;
using ExternalBusinessLogics;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using ApplicationEntity;
using System.ServiceModel;
using AdminUtility;
using ApplicationConstants;
using ApplicationConstants;
using ApplicationObjects;
using Microsoft.IdentityModel.Tokens;

namespace EmployerAgentCorresspondenceService
{
    public class CorrespondenceService : EmployerEntityService.EmployerCorrespondenceService.EmployerCorrespondenceServiceBase
    {
        public CorrespondenceService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region  User Messages

        #region UserMessage Search

        #region MessageInitialData
        public override Task<entDDLData> GetMessageInitialData(Empty request, ServerCallContext context)
        {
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


        #endregion

        #region CreateNewPermitApplicationSearch

        //   [AllowAnonymous]
        public override Task<entUserMessageSearch> CreateUserMessageSearch(Empty request, ServerCallContext aServerCallContext)
        {
            try
            {
                busUserMessageSearch lbusUserMessageSearch = new busUserMessageSearch();
                return Task.FromResult(lbusUserMessageSearch.GetProto());
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region SearchPermitApplication

        //   [AllowAnonymous]
        public override Task<entUserMessageResult> SearchUserMessage(entUserMessageSearch aentUserMessageSearch, ServerCallContext aServerCallContext)
        {
            entUserMessageResult lentUserMessageResult = new entUserMessageResult();
            try
            {
                busUserMessageSearch lbusUserMessageSearch = new busUserMessageSearch();
                lbusUserMessageSearch.GetBus(aentUserMessageSearch);
                busUserMessageSearchSet lbusUserMessageSearchSet = new busUserMessageSearchSet();
                busSearchResultSet<busUserMessageSearchSet> result = new busSearchResultSet<busUserMessageSearchSet>();

                if (lbusUserMessageSearch.iblSortOrder==null)
                {
                    lbusUserMessageSearch.OrderByColumnName = "MM.USER_MESSAGE_ID";
                    lbusUserMessageSearch.Ascending = false;
                }
                lbusUserMessageSearch.Ascending = false;
               
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {

                        lentUserMessageResult.IlstentUserMessageResultset.Add(obj.GetProto());
                    }
                    lentUserMessageResult.TotalCount = result.TotalCount;
                    lentUserMessageResult.PageNumber = result.PageNumber;
                    lentUserMessageResult.PageSize = result.PageSize;
                }
                return Task.FromResult(lentUserMessageResult);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
        #endregion

        #endregion

        #region Detail Screen

        #region CreateNewUserMessage

        [AllowAnonymous]
        public override Task<entUserMessage> CreateNewUserMessage(entLongData lentlongData, ServerCallContext context)
        {
            busUserMessage lbusUserMessage = new busUserMessage();
            try
            {
                lbusUserMessage.idoBase.user_id = Convert.ToString(lentlongData.Data);
                blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                lblUserMessage.CreateNewContact();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusUserMessage.GetProto());
        }
        #endregion

        #region OpenUserMessage

        [AllowAnonymous]
        public override Task<entUserMessage> OpenUserMessage(entLongData lentlongData, ServerCallContext context)
        {
            busUserMessage lbusUserMessage = new busUserMessage();
            try
            {
                if (lentlongData.Data > 0)
                {
                    lbusUserMessage.idoBase.user_id = Convert.ToString(lentlongData.Data);
                    blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                    lblUserMessage.OpenUserMessage();
                }

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusUserMessage.GetProto());
        }
        #endregion

        #region SendUserMessage

        [AllowAnonymous]
        public override Task<entUserMessage> SendUserMessage(entUserMessage aentUserMessage, ServerCallContext context)
        {
            busUserMessage lbusUserMessage = new busUserMessage();
            try
            {
                blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                lblUserMessage.SendUserMessage();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusUserMessage.GetProto());
        }
        #endregion

        #endregion

        #region GetAllReceivedMessages

        // [AllowAnonymous]
        public override Task<entUserMessage> GetAllReceivedMessages(entLongData lentlongData, ServerCallContext context)
        {
            busUserMessage lbusUserMessage = new busUserMessage();
            try
            {
                blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                 lblUserMessage.GetAllReceivedMessages(Convert.ToString(lentlongData));
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusUserMessage.GetProto());
        }
        #endregion
   
        #region GetAllSentMessages

        [AllowAnonymous]
        public override Task<entUserMessage> GetAllSentMessages(entLongData lentlongData, ServerCallContext context)
        {
            busUserMessage lbusUserMessage = new busUserMessage();
            try
            {
                blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                 lblUserMessage.GetAllSentMessages(Convert.ToString(lentlongData));
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusUserMessage.GetProto());
        }
        #endregion       

        #region GetUnreadMessagesTotalCount

        [AllowAnonymous]
        public override Task<entLongData> GetUnreadMessagesTotalCount(entLongData aentLongData, ServerCallContext context)
        {
            busUserMessage lbusUserMessage = new busUserMessage();
        
            try
            {
                long alngUnreadMessagesCount = 0;
                blUserMessage lblUserMessage = new blUserMessage(lbusUserMessage);
                aentLongData.Data = lblUserMessage.GetUnreadMessagesTotalCount(Convert.ToString(aentLongData));
              

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);


        }
        #endregion

        #endregion

       
    }




}

