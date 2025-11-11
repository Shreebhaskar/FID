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

namespace InstitutionProfileService
{
    [Authorize]
    public class InstitutionProfileService : InstitutionEntityService.InstitutionProfileService.InstitutionProfileServiceBase
    {
        public InstitutionProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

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

        //   [AllowAnonymous]
        public override Task<entLongData> SendOTPToInstitutionConatctNo(entInstitutionContacts aentInstitutionContact, ServerCallContext aServerCallContext)
        {
            entLongData aentLongData = new entLongData();
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusInstitutionContact.GetBus(aentInstitutionContact);
                lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                lblInstitutionContact.SendOTPToInstitutionConatctNo();
                aentLongData.Data = lbusInstitutionContact.idoBase.institution_contact_id;

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);
        }
        //   [AllowAnonymous]
        public override Task<entInstitutionContacts> VerifyOTPforInstitutionContactNO(entLongStringData aentLongStringData, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                if (aentLongStringData.Data > 0 && !string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusInstitutionContact.idoBase.institution_contact_id = aentLongStringData.Data;
                    lbusInstitutionContact.idoBase.temp_otp = Convert.ToInt32(aentLongStringData.Data1);
                    blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                    lblInstitutionContact.VerifyOTPforInstitutionContactNO();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionContact.GetProto());
        }

        //   [AllowAnonymous]
        public override Task<entInstitutionContacts> ChangePasswordForInstitutionContact(entInstitutionContacts aentInstitutionContact, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                if (aentInstitutionContact != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContact.GetBus(aentInstitutionContact);
                    lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                    lblInstitutionContact.ChangePasswordForempolyerContact(aentInstitutionContact.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionContact.GetProto());
        }
        //   [AllowAnonymous]
        public override Task<entInstitutionContacts> ResetPasswordForInstitutionContacts(entInstitutionContacts aentInstitutionContact, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                if (aentInstitutionContact != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContact.GetBus(aentInstitutionContact);
                    lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                    lblInstitutionContact.ResetPasswordForInstitutioncontacts();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusInstitutionContact.GetProto());
        }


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


        
    }
}
