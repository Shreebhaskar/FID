using ApplicationEntity;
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
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using ApplicationUtility;
using AdminUtility;
using ApplicationConstants;

namespace EmployerAgentProfileService
{
    [Authorize]
    public class EmployerProfileService : EmployerEntityService.EmployerProfileService.EmployerProfileServiceBase
    {
        public EmployerProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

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

     //   [AllowAnonymous]
        public override Task<entLongData> SendOTPToEmployerConatctNo(entEmployerContacts aentEmployerContacts, ServerCallContext aServerCallContext)
        {
            entLongData aentLongData = new entLongData();
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusEmployerContacts.GetBus(aentEmployerContacts);
                lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployerContacts lblEmployerDocuments = new blEmployerContacts(lbusEmployerContacts);
                lblEmployerDocuments.SendOTPToEmployerConatctNo();
                aentLongData.Data = lbusEmployerContacts.idoBase.employer_contact_id;

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);
        }
     //   [AllowAnonymous]
        public override Task<entEmployerContacts> VerifyOTPforEmployerContactNO(entLongStringData aentLongStringData, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentLongStringData.Data > 0 && !string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusEmployerContacts.idoBase.employer_contact_id = aentLongStringData.Data;
                    lbusEmployerContacts.idoBase.temp_otp = Convert.ToInt32(aentLongStringData.Data1);
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.VerifyOTPforEmployerContactNO();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

     //   [AllowAnonymous]
        public override Task<entEmployerContacts> ChangePasswordForempolyercontact(entEmployerContacts aentEmployerContacts, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentEmployerContacts != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.GetBus(aentEmployerContacts);
                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ChangePasswordForempolyerContact(aentEmployerContacts.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
     //   [AllowAnonymous]
        public override Task<entEmployerContacts> ResetPasswordForEmployerContacts(entEmployerContacts aentEmployerContacts, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentEmployerContacts != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.GetBus(aentEmployerContacts);
                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.ResetPasswordForEmployercontacts();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmployerContacts.GetProto());
        }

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
    }
}
