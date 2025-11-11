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

namespace EmployerAgentConatctService
{
    [Authorize]
    public class EmployerContactService : EmployerEntityService.EmployerContactService.EmployerContactServiceBase
    {
        public EmployerContactService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region EmployerContact

        #region GetEmployerContactInitialData

        [AllowAnonymous]
        public override Task<entDDLData> GetEmployerContactInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmployerConstants.Employer.active_inactive_status_id + "," + EmployerConstants.Employer.contact_type_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id + "," + MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerContactStatus", EmployerConstants.Employer.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmployerContactType", EmployerConstants.Employer.contact_type_id, lentconfigValueList);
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

        #region CreateNewEmployerContactSearch

        [AllowAnonymous]
        public override Task<entEmployerContactsSearch> CreateNewEmployerContactSearch(Empty empty, ServerCallContext context)
        {
            busEmployerContactsSearch lbusEmployerContactSearch = new busEmployerContactsSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerContactSearch.GetProto());
        }
        #endregion

        #region SearchEmployerContact

        [AllowAnonymous]
        public override Task<entEmployerContactsSearchResult> SearchEmployerContact(entEmployerContactsSearch lEmployerContactSearch, ServerCallContext context)
        {
            entEmployerContactsSearchResult lentEmployerContactSearchResult = new entEmployerContactsSearchResult();
            try
            {
                busEmployerContactsSearch lbusEmployerContactSearch = new busEmployerContactsSearch();
                lbusEmployerContactSearch.GetBus(lEmployerContactSearch);
                if (string.IsNullOrEmpty(lbusEmployerContactSearch.isortcolumn))
                {
                    lbusEmployerContactSearch.OrderByColumnName = "AEC.EMPLOYER_CONTACT_ID";
                    lbusEmployerContactSearch.Ascending = false;
                }
                busSearchResultSet<busEmployerContactsSearchSet> result = blBase.SearchResultSetByPage<busEmployerContactsSearchSet, busEmployerContactsSearch>(lbusEmployerContactSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmployerContactSearchResult.PlstentEmployerContactsSearchResultset.Add(obj.GetProto());
                    }
                    lentEmployerContactSearchResult.TotalCount = result.TotalCount;
                    lentEmployerContactSearchResult.PageNumber = result.PageNumber;
                    lentEmployerContactSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmployerContactSearchResult);
        }
        #endregion

        #region CreateNewEmployerContact

        [AllowAnonymous]
        public override Task<entEmployerContacts> CreateNewEmployerContact(entLongData aentLongData, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                lbusEmployerContacts.idoBase.employer_id = aentLongData.Data;
                lblEmployerContacts.CreateNewEmployerContact();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
        #endregion

        #region SaveEmployerContact

        [AllowAnonymous]
        public override Task<entEmployerContacts> SaveEmployerContact(entEmployerContacts aentEmployerContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (aentEmployerContact != null)
                {
                    lbusEmployerContacts.GetBus(aentEmployerContact);
                    lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblEmployerContacts.SaveEmployerContact();
                    if (lbusEmployerContacts.errorMsgList == null || lbusEmployerContacts.errorMsgList.Count == 0)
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


            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
        #endregion

        #region SaveEmployerContactProfile

        [AllowAnonymous]
        public override Task<entEmployerContacts> SaveEmployerContactProfile(entEmployerContacts aentEmployerContacts, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                lbusEmployerContacts.GetBus(aentEmployerContacts);
                lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                lblEmployerContacts.UploadContactPhoto();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
        #endregion

        #region OpenEmployerContact

        [AllowAnonymous]
        public override Task<entEmployerContacts> OpenEmployerContact(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                lbusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployerContacts.errorMsgList = new List<uMessage>();
                if (aentLongData?.Data > 0)
                {
                    lbusEmployerContacts.idoBase.employer_contact_id = aentLongData.Data;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.OpenEmployerContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmployerContacts.GetProto());
        }
        #endregion

        #region DeleteEmployerContact

        [AllowAnonymous]
        public override Task<entEmployerContacts> DeleteEmployerContact(entLongData aentLongData, ServerCallContext context)
        {
            busEmployerContacts lbusEmployerContact = new busEmployerContacts();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmployerContact.GetProto());
        }
        #endregion

        #endregion


        #region OpenEmployer
        public override Task<entStringData> OpenEmployer(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmployerContactPermitType lbusEmployerContactPermitType = new busEmployerContactPermitType();
            entStringData lentStringData = new entStringData();
            try
            {
                lbusEmployerContactPermitType.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmployerContactPermitType.errorMsgList = new List<uMessage>();
                if (aentLongData?.Data > 0)
                {                  
                    lbusEmployerContactPermitType.idoBase.employer_contact_id = aentLongData.Data;
                    blEmployerContactPermitType lblEmployerContactPermitType = new blEmployerContactPermitType(lbusEmployerContactPermitType);
                    lentStringData = lblEmployerContactPermitType.OpenEmployerContactPermitType();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lentStringData);
        }
        #endregion
    }
}
