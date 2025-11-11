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

namespace InstitutionConatctService
{
    [Authorize]
    public class InstitutionContactService : InstitutionEntityService.InstitutionContactService.InstitutionContactServiceBase
    {
        public InstitutionContactService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region InstitutionContact

        #region GetInstitutionContactInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetInstitutionContactInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = InstitutionConstants.Institution.active_inactive_status_id + "," +
                    InstitutionConstants.Institution.contact_type_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id + "," +
                    MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionContactStatus", InstitutionConstants.Institution.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLInstitutionContactType", InstitutionConstants.Institution.contact_type_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProvince", MasterConstants.Address.Province_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLIsland", MasterConstants.Address.Island_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLTikina", MasterConstants.Address.Tikina_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLCityVillage", MasterConstants.Address.City_or_Village_Id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region CreateNewInstitutionContactSearch

     //   [AllowAnonymous]
        public override Task<entInstitutionContactsSearch> CreateNewInstitutionContactSearch(Empty empty, ServerCallContext context)
        {
            busInstitutionContactsSearch lbusInstitutionContactSearch = new busInstitutionContactsSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusInstitutionContactSearch.GetProto());
        }
        #endregion

        #region SearchInstitutionContact

     //   [AllowAnonymous]
        public override Task<entInstitutionContactsSearchResult> SearchInstitutionContact(entInstitutionContactsSearch lInstitutionContactSearch, ServerCallContext context)
        {
            entInstitutionContactsSearchResult lentInstitutionContactSearchResult = new entInstitutionContactsSearchResult();
            try
            {
                busInstitutionContactsSearch lbusInstitutionContactSearch = new busInstitutionContactsSearch();
                lbusInstitutionContactSearch.GetBus(lInstitutionContactSearch);
                if (string.IsNullOrEmpty(lbusInstitutionContactSearch.isortcolumn))
                {
                    lbusInstitutionContactSearch.OrderByColumnName = "INS.INSTITUTION_CONTACT_ID";
                    lbusInstitutionContactSearch.Ascending = false;
                }
                busSearchResultSet<busInstitutionContactsSearchSet> result = blBase.SearchResultSetByPage<busInstitutionContactsSearchSet, busInstitutionContactsSearch>(lbusInstitutionContactSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentInstitutionContactSearchResult.PlstentInstitutionContactsSearchResultset.Add(obj.GetProto());
                    }
                    lentInstitutionContactSearchResult.TotalCount = result.TotalCount;
                    lentInstitutionContactSearchResult.PageNumber = result.PageNumber;
                    lentInstitutionContactSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentInstitutionContactSearchResult);
        }
        #endregion

        #region CreateNewInstitutionContact

     //   [AllowAnonymous]
        public override Task<entInstitutionContacts> CreateNewInstitutionContact(Empty empty, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                lblInstitutionContact.CreateNewInstitutionContact();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusInstitutionContact.GetProto());
        }
        #endregion

        #region SaveInstitutionContact

     //   [AllowAnonymous]
        public override Task<entInstitutionContacts> SaveInstitutionContact(entInstitutionContacts aentInstitutionContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                if (aentInstitutionContact != null)
                {
                    lbusInstitutionContact.GetBus(aentInstitutionContact);
                    lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblInstitutionContact.SaveInstitutionContact();
                    if (lbusInstitutionContact.errorMsgList == null || lbusInstitutionContact.errorMsgList.Count == 0)
                    {
                        DBInfo.iDBInfo.EndTransaction();
                    }
                    else
                    {
                        DBInfo.iDBInfo.RollbackTransaction();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusInstitutionContact.GetProto());
        }
        #endregion

        #region SaveInstitutionContactProfile

     //   [AllowAnonymous]
        public override Task<entInstitutionContacts> SaveInstitutionContactProfile(entInstitutionContacts aentInstitutionContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                lbusInstitutionContact.GetBus(aentInstitutionContact);
                lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                lblInstitutionContact.UploadContactPhoto();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitutionContact.GetProto());
        }
        #endregion

        #region OpenInstitutionContact

     //   [AllowAnonymous]
        public override Task<entInstitutionContacts> OpenInstitutionContact(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
                lbusInstitutionContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusInstitutionContact.errorMsgList = new List<uMessage>();
                if (aentLongData?.Data > 0)
                {
                    lbusInstitutionContact.idoBase.institution_contact_id = aentLongData.Data;
                    blInstitutionContacts lblInstitutionContact = new blInstitutionContacts(lbusInstitutionContact);
                    lblInstitutionContact.OpenInstitutionContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusInstitutionContact.GetProto());
        }
        #endregion

        #region DeleteInstitutionContact

     //   [AllowAnonymous]
        public override Task<entInstitutionContacts> DeleteInstitutionContact(entLongData aentLongData, ServerCallContext context)
        {
            busInstitutionContacts lbusInstitutionContact = new busInstitutionContacts();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusInstitutionContact.GetProto());
        }
        #endregion

        #endregion

        #region Create Student Permit Based on Permit No

        public override Task<entStudentPermitStatus> CreateStudyPermitStatus(entStringData lentStringData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busStudentPermitStatus lbusStudentPermitStatus = new busStudentPermitStatus();
            try
            {
                lbusStudentPermitStatus.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusStudentPermitStatus.errorMsgList = new List<uMessage>();
                if (lentStringData != null)
                {
                    lbusStudentPermitStatus.idoBase.permit_no = lentStringData.Data;
                    blStudentPermitStatus lblStudentPermitStatus = new blStudentPermitStatus(lbusStudentPermitStatus);
                    lblStudentPermitStatus.CreateStudyPermitStatus();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusStudentPermitStatus.GetProto());
        }
        #endregion

        #region Save Student Permit Status

        public override Task<entStudentPermitStatus> SaveStudyPermitStatus(entStudentPermitStatus lentStudentPermitStatus, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busStudentPermitStatus lbusStudentPermitStatus = new busStudentPermitStatus();
            try
            {
                lbusStudentPermitStatus.GetBus(lentStudentPermitStatus);
                lbusStudentPermitStatus.userInfo = DBInfo.iDBInfo.iUserInfo;
                blStudentPermitStatus lblStudentPermitStatus = new blStudentPermitStatus(lbusStudentPermitStatus);
                lblStudentPermitStatus.SaveStudyPermitStatus();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusStudentPermitStatus.GetProto());
        }
        #endregion

        #region OpenStudyPermitStatus

        //   [AllowAnonymous]
        public override Task<entStudentPermitStatus> OpenStudyPermitStatus(entLongData lentlongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busStudentPermitStatus lbusStudentPermitStatus = new busStudentPermitStatus();
            try
            {
                lbusStudentPermitStatus.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusStudentPermitStatus.errorMsgList = new List<uMessage>();
                if (lentlongData.Data > 0)
                {
                    lbusStudentPermitStatus.idoBase.student_permit_status_id = lentlongData.Data;
                    blStudentPermitStatus lblStudentPermitStatus = new blStudentPermitStatus(lbusStudentPermitStatus);
                    lblStudentPermitStatus.OpenStudyPermitStatus();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusStudentPermitStatus.GetProto());
        }

        #endregion
    }
}
