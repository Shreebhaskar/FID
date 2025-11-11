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

namespace EmbassyConatctService
{
    [Authorize]
    public class EmbassyContactService : EmbassyEntityService.EmbassyContactService.EmbassyContactServiceBase
    {
        public EmbassyContactService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region EmbassyContact

        #region GetEmbassyContactInitialData

     //   [AllowAnonymous]
        public override Task<entDDLData> GetEmbassyContactInitialData(Empty empty, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = EmbassyConstants.Embassy.active_inactive_status_id + "," +
                    EmbassyConstants.Embassy.contact_type_id + "," + MasterConstants.Address.Province_Id + "," + MasterConstants.Address.Island_Id + "," +
                    MasterConstants.Address.Tikina_Id + "," + MasterConstants.Address.City_or_Village_Id;

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyContactStatus", EmbassyConstants.Embassy.active_inactive_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetConfigValuesfromlist("DDLEmbassyContactType", EmbassyConstants.Embassy.contact_type_id, lentconfigValueList);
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

        #region CreateNewEmbassyContactSearch

     //   [AllowAnonymous]
        public override Task<entEmbassyContactsSearch> CreateNewEmbassyContactSearch(Empty empty, ServerCallContext context)
        {
            busEmbassyContactsSearch lbusEmbassyContactSearch = new busEmbassyContactsSearch();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmbassyContactSearch.GetProto());
        }
        #endregion

        #region SearchEmbassyContact

     //   [AllowAnonymous]
        public override Task<entEmbassyContactsSearchResult> SearchEmbassyContact(entEmbassyContactsSearch lEmbassyContactSearch, ServerCallContext context)
        {
            entEmbassyContactsSearchResult lentEmbassyContactSearchResult = new entEmbassyContactsSearchResult();
            try
            {
                busEmbassyContactsSearch lbusEmbassyContactSearch = new busEmbassyContactsSearch();
                lbusEmbassyContactSearch.GetBus(lEmbassyContactSearch);
                if (string.IsNullOrEmpty(lbusEmbassyContactSearch.isortcolumn))
                {
                    lbusEmbassyContactSearch.OrderByColumnName = "EBC.EMBASSY_CONTACT_ID";
                    lbusEmbassyContactSearch.Ascending = false;
                }
                busSearchResultSet<busEmbassyContactsSearchSet> result = blBase.SearchResultSetByPage<busEmbassyContactsSearchSet, busEmbassyContactsSearch>(lbusEmbassyContactSearch);
                if (result.SearchResult != null && result.SearchResult.Count > 0)
                {
                    foreach (var obj in result.SearchResult)
                    {
                        lentEmbassyContactSearchResult.PlstentEmbassyContactsSearchResultset.Add(obj.GetProto());
                    }
                    lentEmbassyContactSearchResult.TotalCount = result.TotalCount;
                    lentEmbassyContactSearchResult.PageNumber = result.PageNumber;
                    lentEmbassyContactSearchResult.PageSize = result.PageSize;
                }
            }

            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentEmbassyContactSearchResult);
        }
        #endregion

        #region CreateNewEmbassyContact

     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> CreateNewEmbassyContact(Empty empty, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                lblEmbassyContact.CreateNewEmbassyContact();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmbassyContact.GetProto());
        }
        #endregion

        #region SaveEmbassyContact

     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> SaveEmbassyContact(entEmbassyContacts aentEmbassyContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                if (aentEmbassyContact != null)
                {
                    lbusEmbassyContact.GetBus(aentEmbassyContact);
                    lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                    DBInfo.iDBInfo.BeginTransaction();
                    lblEmbassyContact.SaveEmbassyContact();
                    if (lbusEmbassyContact.errorMsgList == null || lbusEmbassyContact.errorMsgList.Count == 0)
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


            return Task.FromResult(lbusEmbassyContact.GetProto());
        }
        #endregion

        #region SaveEmbassyContactProfile

     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> SaveEmbassyContactProfile(entEmbassyContacts aentEmbassyContact, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                lbusEmbassyContact.GetBus(aentEmbassyContact);
                lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                lblEmbassyContact.UploadContactPhoto();
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassyContact.GetProto());
        }
        #endregion

        #region OpenEmbassyContact

     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> OpenEmbassyContact(entLongData aentLongData, ServerCallContext context)
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
                lbusEmbassyContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusEmbassyContact.errorMsgList = new List<uMessage>();
                if (aentLongData?.Data > 0)
                {
                    lbusEmbassyContact.idoBase.embassy_contact_id = aentLongData.Data;
                    blEmbassyContacts lblEmbassyContact = new blEmbassyContacts(lbusEmbassyContact);
                    lblEmbassyContact.OpenEmbassyContact();
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }

            return Task.FromResult(lbusEmbassyContact.GetProto());
        }
        #endregion

        #region DeleteEmbassyContact

     //   [AllowAnonymous]
        public override Task<entEmbassyContacts> DeleteEmbassyContact(entLongData aentLongData, ServerCallContext context)
        {
            busEmbassyContacts lbusEmbassyContact = new busEmbassyContacts();
            try
            {
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }


            return Task.FromResult(lbusEmbassyContact.GetProto());
        }
        #endregion

        #endregion
    }
}
