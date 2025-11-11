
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
using DocumentFormat.OpenXml.Office2010.Word;

namespace EmployerAgentCompanyProfileService
{
    [Authorize]
    public class EmployerCompanyProfileService : EmployerEntityService.EmployerCompanyProfileService.EmployerCompanyProfileServiceBase
    {
        public EmployerCompanyProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region Company Profile

        #region GetEmployerInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetEmployerInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmployerConstants.Employer.industry_type_id + ","
                + EmployerConstants.Employer.organization_type_id + "," + EmployerConstants.Employer.active_inactive_status_id + "," + MasterConstants.Address.Province_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerIndustryType", EmployerConstants.Employer.industry_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerOrganizationType", EmployerConstants.Employer.organization_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerStatus", EmployerConstants.Employer.active_inactive_status_id, lentconfigValueList);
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

        #region SaveEmployer

     //   [AllowAnonymous]
        public override Task<entEmployer> SaveEmployer(entEmployer aentEmployer, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.GetBus(aentEmployer);
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployer.errorMsgList = new List<uMessage>();
                blEmployer lblEmployer = new blEmployer(lbusEmployer);
                lblEmployer.SaveEmployer();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region SaveEmployerLogo

     //   [AllowAnonymous]
        public override Task<entEmployer> UploadEmployerLogo(entEmployer aentEmployer, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.GetBus(aentEmployer);
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployer lblEmployer = new blEmployer(lbusEmployer);
                lblEmployer.SavePhotoFileForEmployer();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region SaveEmployerAddress

     //   [AllowAnonymous]
        public override Task<entEmployer> SaveEmployerAddress(entEmployer aentEmployer, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.GetBus(aentEmployer);
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployer lblEmployer = new blEmployer(lbusEmployer);
                lblEmployer.SaveAddressForEmployer();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region OpenEmployerWithChilds

     //   [AllowAnonymous]
        public override Task<entEmployer> OpenEmployerWithChilds(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployer lbusEmployer = new busEmployer();
            try
            {
                lbusEmployer.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployer.errorMsgList = new List<uMessage>();
                if (lentlongData?.Data > 0)
                {
                    lbusEmployer.idoBase.employer_id = lentlongData.Data;
                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                    lblEmployer.OpenEmployerWithChilds();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployer.GetProto());
        }

        #endregion

        #region ViewEmployerDocument

     //   [AllowAnonymous]
        public override Task<entByteData> ViewEmployerDocument(entLongData aDocumentId, ServerCallContext aServerCallContext)
        {
            entByteData lentByteData = new entByteData();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
                lbusEmployerDocuments.idoBase.employer_document_id = aDocumentId.Data;
                blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                byte[] ViewResult = lblEmployerDocuments.ViewEmployerDocument();
                lentByteData.ContentType = lbusEmployerDocuments.ientDocumentFile.DocumentType;
                lentByteData.ByteData = ByteString.CopyFrom(ViewResult.ToArray());

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region Upload Employer Document

     //   [AllowAnonymous]
        public override Task<entEmployerDocuments> UploadSingleDocument(entEmployerDocuments request, ServerCallContext context)
        {
            entEmployerDocuments lentEmployerDocuments = new entEmployerDocuments();
            try
            {
                busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
                lbusEmployerDocuments.GetBus(request);
                blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);

                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                DBInfo.iDBInfo.BeginTransaction();

                lblEmployerDocuments.UploadEmployerDocument();
                DBInfo.iDBInfo.EndTransaction();

                return Task.FromResult(lblEmployerDocuments.ibusEmployerDocuments.GetProto());
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                throw ex.ReThrowException();
            }
        }

        #endregion

        #region Open Employer Document

     //   [AllowAnonymous]
        public override Task<entEmployerDocuments> LoadEmployerDocument(entLongData request, ServerCallContext context)
        {
            busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
               
                lbusEmployerDocuments.idoBase.employer_document_id = request.Data;
                blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(lbusEmployerDocuments);
                lblEmployerDocuments.LoadEmployerDocument();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerDocuments.GetProto());
        }

        #endregion

        #endregion
    }
}
