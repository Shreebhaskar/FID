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

namespace InstitutionCompanyProfileService
{
    [Authorize]
    public class InstitutionCompanyProfileService : InstitutionEntityService.InstitutionCompanyProfileService.InstitutionCompanyProfileServiceBase
    {
        public InstitutionCompanyProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Company Profile

        #region GetInstitutionInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetInstitutionInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = InstitutionConstants.Institution.industry_type_id + ","
                + InstitutionConstants.Institution.organization_type_id + "," + InstitutionConstants.Institution.active_inactive_status_id + "," + MasterConstants.Address.Province_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionIndustryType", InstitutionConstants.Institution.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionOrganizationType", InstitutionConstants.Institution.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionStatus", InstitutionConstants.Institution.active_inactive_status_id, lentconfigValueList);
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

        #region SaveInstitution

     //   [AllowAnonymous]
        public override Task<entInstitution> SaveInstitution(entInstitution aentInstitution, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.GetBus(aentInstitution);
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitution.errorMsgList = new List<uMessage>();
                blInstitution lblInstitution = new blInstitution(lbusInstitution);
                lblInstitution.SaveInstitution();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region SaveInstitutionLogo

     //   [AllowAnonymous]
        public override Task<entInstitution> UploadInstitutionLogo(entInstitution aentInstitution, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.GetBus(aentInstitution);
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitution lblInstitution = new blInstitution(lbusInstitution);
                lblInstitution.SavePhotoFileForInstitution();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region SaveInstitutionAddress

     //   [AllowAnonymous]
        public override Task<entInstitution> SaveInstitutionAddress(entInstitution aentInstitution, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.GetBus(aentInstitution);
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitution lblInstitution = new blInstitution(lbusInstitution);
                lblInstitution.SaveAddressForInstitution();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region OpenInstitutionWithChilds

     //   [AllowAnonymous]
        public override Task<entInstitution> OpenInstitutionWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitution lbusInstitution = new busInstitution();
            try
            {
                lbusInstitution.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitution.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusInstitution.idoBase.institution_id = lentlongData.Data;
                    blInstitution lblInstitution = new blInstitution(lbusInstitution);
                    lblInstitution.OpenInstitutionWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitution.GetProto());
        }

        #endregion

        #region ViewInstitutionDocument

     //   [AllowAnonymous]
        public override Task<entByteData> ViewInstitutionDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
                lbusInstitutionDocuments.idoBase.institution_document_id = aDocumentId.Data;
                blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                byte[] ViewResult = lblInstitutionDocuments.ViewInstitutionDocument();
                lentByteData.ContentType = lbusInstitutionDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region Upload Institution Document

     //   [AllowAnonymous]
        public override Task<entInstitutionDocuments> UploadSingleDocument(entInstitutionDocuments request, ServerCallContext context)
        {
            entInstitutionDocuments lentInstitutionDocuments = new entInstitutionDocuments();
            try
            {
                busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
                lbusInstitutionDocuments.GetBus(request);
                blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);

                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                lblInstitutionDocuments.UploadInstitutionDocument();
                DBInfo.iDBInfo.EndTransaction();

                return Task.FromResult(lblInstitutionDocuments.ibusInstitutionDocuments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Open Institution Document

     //   [AllowAnonymous]
        public override Task<entInstitutionDocuments> LoadInstitutionDocument(entLongData request, ServerCallContext context)
        {
            busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
             
                lbusInstitutionDocuments.idoBase.institution_document_id = request.Data;
                blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(lbusInstitutionDocuments);
                lblInstitutionDocuments.LoadInstitutionDocument();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionDocuments.GetProto());
        }

        #endregion


        #endregion
    }
}
