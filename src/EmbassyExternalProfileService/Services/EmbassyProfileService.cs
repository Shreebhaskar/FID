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

namespace EmbassyProfileService
{
    [Authorize]
    public class EmbassyProfileService : EmbassyEntityService.EmbassyProfileService.EmbassyProfileServiceBase
    {
        public EmbassyProfileService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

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

     //   [AllowAnonymous]
        public override Task<entLongData> SendOTPToEmbassyConatctNo(entEmbassyContacts aentEmbassyContact, ServerCallContext aServerCallContext)
        {
            entLongData aentLongData = new entLongData();
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            try
            {
                lbusEmbassyContact.GetBus(aentEmbassyContact);
                lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                lblEmbassyContact.SendOTPToEmbassyConatctNo();
                aentLongData.Data = lbusEmbassyContact.idoBase.embassy_contact_id;

            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(aentLongData);
        }
     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> VerifyOTPforEmbassyContactNO(entLongStringData aentLongStringData, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                if (aentLongStringData.Data > 0 && !string.IsNullOrWhiteSpace(aentLongStringData.Data1))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    lbusEmbassyContact.idoBase.embassy_contact_id = aentLongStringData.Data;
                    lbusEmbassyContact.idoBase.temp_otp = Convert.ToInt32(aentLongStringData.Data1);
                    blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                    lblEmbassyContact.VerifyOTPforEmbassyContactNO();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyContact.GetProto());
        }

     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> ChangePasswordForEmbassyContact(entEmbassyContacts aentEmbassyContact, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                if (aentEmbassyContact != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContact.GetBus(aentEmbassyContact);
                    lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                    lblEmbassyContact.ChangePasswordForempolyerContact(aentEmbassyContact.EncryptionToken.ToList());
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyContact.GetProto());
        }
     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> ResetPasswordForEmbassyContacts(entEmbassyContacts aentEmbassyContact, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                if (aentEmbassyContact != null)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContact.GetBus(aentEmbassyContact);
                    lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                    lblEmbassyContact.ResetPasswordForEmbassycontacts();

                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusEmbassyContact.GetProto());
        }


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
    }
}
