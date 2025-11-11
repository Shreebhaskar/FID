using ApplicationObjects;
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
using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;

namespace EmployerAgentCompanyProfileService
{
    [Authorize]
    public class AgentCompanyProfileService : AgentEntityService.AgentCompanyProfileService.AgentCompanyProfileServiceBase
    {
        public AgentCompanyProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Company Profile

        #region GetAgentInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetAgentInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = AgentConstants.Agent.industry_type_id + ","
                + AgentConstants.Agent.organization_type_id + "," + AgentConstants.Agent.active_inactive_status_id + "," + MasterConstants.Address.Province_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentIndustryType", AgentConstants.Agent.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentOrganizationType", AgentConstants.Agent.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLAgentStatus", AgentConstants.Agent.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region SaveAgent

     //   [AllowAnonymous]
        public override Task<entAgent> SaveAgent(entAgent aentAgent, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.GetBus(aentAgent);
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgent.errorMsgList = new List<uMessage>();
                blAgent lblAgent = new blAgent(lbusAgent);
                lblAgent.SaveAgent();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region SaveAgentLogo

     //   [AllowAnonymous]
        public override Task<entAgent> UploadAgentLogo(entAgent aentAgent, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.GetBus(aentAgent);
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgent lblAgent = new blAgent(lbusAgent);
                lblAgent.SavePhotoFileForAgent();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region SaveAgentAddress

     //   [AllowAnonymous]
        public override Task<entAgent> SaveAgentAddress(entAgent aentAgent, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.GetBus(aentAgent);
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgent lblAgent = new blAgent(lbusAgent);
                lblAgent.SaveAddressForAgent();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region OpenAgentWithChilds

     //   [AllowAnonymous]
        public override Task<entAgent> OpenAgentWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busAgent lbusAgent = new busAgent();
            try
            {
                lbusAgent.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusAgent.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusAgent.idoBase.agent_id = lentlongData.Data;
                    blAgent lblAgent = new blAgent(lbusAgent);
                    lblAgent.OpenAgentWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusAgent.GetProto());
        }

        #endregion

        #region ViewAgentDocument

     //   [AllowAnonymous]
        public override Task<entByteData> ViewAgentDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                lbusAgentDocuments.idoBase.agent_document_id = aDocumentId.Data;
                blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                byte[] ViewResult = lblAgentDocuments.ViewAgentDocument();
                lentByteData.ContentType = lbusAgentDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region Upload Agent Document

     //   [AllowAnonymous]
        public override Task<entAgentDocuments> UploadSingleDocument(entAgentDocuments request, ServerCallContext context)
        {
            entAgentDocuments lentAgentDocuments = new entAgentDocuments();
            try
            {
                busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
                lbusAgentDocuments.GetBus(request);
                blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);

                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                lblAgentDocuments.UploadAgentDocument();
                DBInfo.iDBInfo.EndTransaction();

                return Task.FromResult(lblAgentDocuments.ibusAgentDocuments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Open Agent Document

     //   [AllowAnonymous]
        public override Task<entAgentDocuments> LoadAgentDocument(entLongData request, ServerCallContext context)
        {
            busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
             
                lbusAgentDocuments.idoBase.agent_document_id = request.Data;
                blAgentDocuments lblAgentDocuments = new blAgentDocuments(lbusAgentDocuments);
                lblAgentDocuments.LoadAgentDocument();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusAgentDocuments.GetProto());
        }

        #endregion


        #endregion
    }
}
