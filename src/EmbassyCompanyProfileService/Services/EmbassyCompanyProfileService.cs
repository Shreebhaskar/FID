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

namespace EmbassyCompanyProfileService
{
    [Authorize]
    public class EmbassyCompanyProfileService : EmbassyEntityService.EmbassyCompanyProfileService.EmbassyCompanyProfileServiceBase
    {
        public EmbassyCompanyProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Company Profile

        #region GetEmbassyInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetEmbassyInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmbassyConstants.Embassy.industry_type_id + ","
                + EmbassyConstants.Embassy.organization_type_id + "," + EmbassyConstants.Embassy.active_inactive_status_id + "," + MasterConstants.Address.Province_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyIndustryType", EmbassyConstants.Embassy.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyOrganizationType", EmbassyConstants.Embassy.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyStatus", EmbassyConstants.Embassy.active_inactive_status_id, lentconfigValueList);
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

        #region SaveEmbassy

     //   [AllowAnonymous]
        public override Task<entEmbassy> SaveEmbassy(entEmbassy aentEmbassy, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.GetBus(aentEmbassy);
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassy.errorMsgList = new List<uMessage>();
                blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                lblEmbassy.SaveEmbassy();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region SaveEmbassyLogo

     //   [AllowAnonymous]
        public override Task<entEmbassy> UploadEmbassyLogo(entEmbassy aentEmbassy, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.GetBus(aentEmbassy);
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                lblEmbassy.SavePhotoFileForEmbassy();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region SaveEmbassyAddress

     //   [AllowAnonymous]
        public override Task<entEmbassy> SaveEmbassyAddress(entEmbassy aentEmbassy, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.GetBus(aentEmbassy);
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                lblEmbassy.SaveAddressForEmbassy();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region OpenEmbassyWithChilds

     //   [AllowAnonymous]
        public override Task<entEmbassy> OpenEmbassyWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassy lbusEmbassy = new busEmbassy();
            try
            {
                lbusEmbassy.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassy.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusEmbassy.idoBase.embassy_id = lentlongData.Data;
                    blEmbassy lblEmbassy = new blEmbassy(lbusEmbassy);
                    lblEmbassy.OpenEmbassyWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassy.GetProto());
        }

        #endregion

        #region ViewEmbassyDocument

     //   [AllowAnonymous]
        public override Task<entByteData> ViewEmbassyDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
                lbusEmbassyDocuments.idoBase.embassy_document_id = aDocumentId.Data;
                blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                byte[] ViewResult = lblEmbassyDocuments.ViewEmbassyDocument();
                lentByteData.ContentType = lbusEmbassyDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region Upload Embassy Document

     //   [AllowAnonymous]
        public override Task<entEmbassyDocuments> UploadSingleDocument(entEmbassyDocuments request, ServerCallContext context)
        {
            entEmbassyDocuments lentEmbassyDocuments = new entEmbassyDocuments();
            try
            {
                busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
                lbusEmbassyDocuments.GetBus(request);
                blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);

                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                lblEmbassyDocuments.UploadEmbassyDocument();
                DBInfo.iDBInfo.EndTransaction();

                return Task.FromResult(lblEmbassyDocuments.ibusEmbassyDocuments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Open Embassy Document

     //   [AllowAnonymous]
        public override Task<entEmbassyDocuments> LoadEmbassyDocument(entLongData request, ServerCallContext context)
        {
            busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
             
                lbusEmbassyDocuments.idoBase.embassy_document_id = request.Data;
                blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(lbusEmbassyDocuments);
                lblEmbassyDocuments.LoadEmbassyDocument();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyDocuments.GetProto());
        }

        #endregion


        #endregion
    }
}
