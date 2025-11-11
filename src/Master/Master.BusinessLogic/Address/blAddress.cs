using AdminUtility;
using ApplicationConstants;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.BusinessObject;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using ApplicationObjects;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Master.BusinessLogic
{
    public class blAddress : blBase
    {
        public busAddress ibusAddress { get; private set; }

        public blAddress(busAddress abusAddress)
            : base(abusAddress)
        {
            ibusAddress = abusAddress;
            iDLBase = new dlBase(abusAddress.idoBase);
        }


        #region Create New Address

        public void CreateNewAddress()
        {
            try
            {
                ibusAddress = new busAddress();
                UpdateColumnValuesBasedOnForeignerOrLocal();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Save Address
        public override busBase BeforeSave()
        {
            if (ibusAddress.idoBase.iOldColumnValues != null &&
             ibusAddress.idoBase.iOldColumnValues.Count > 0)
            {
                int i_previous_update_seq = 0;
                int.TryParse(ApplicationWrapper.GetOldColumnValue(ibusAddress.idoBase.iOldColumnValues["UPDATE_SEQ"]), out i_previous_update_seq);
                ibusAddress.idoBase.previous_update_seq = i_previous_update_seq;
            }
            GetCountryTypeByCountry();
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return ibusAddress;
        }

        public void SaveAddress()
        {
            try
            {
                
                if (ibusAddress != null && ibusAddress.idoBase != null)
                {
                    ibusAddress.idoBase.country_id= MasterConstants.nationality_id;
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public override busBase AfterSave()
        {
            iDLBase.UpdateConfigValueDescription();
            return base.AfterSave();
        }


        internal void UpdateColumnValuesBasedOnForeignerOrLocal()
        {
            if (string.Equals(ibusAddress.idoBase.address_type, MasterConstants.Address.Is_Local_Address))
            {
                ibusAddress.idoBase.province_state = string.Empty;
                ibusAddress.idoBase.island_district = string.Empty;
                //ibusAddress.idoBase.location_country = string.Empty;
                //ibusAddress.idoBase.municipality_city = string.Empty;
            }
            else
            {
                ibusAddress.idoBase.province_value = string.Empty;
                ibusAddress.idoBase.island_value = string.Empty;
                //ibusAddress.idoBase.location_value = string.Empty;
                //ibusAddress.idoBase.municipality_value = string.Empty;
            }
        }

        #region Validate Address
        private void ValidateAddress()
        {
            try
            {
                if (ibusAddress != null && ibusAddress.idoBase != null)
                {
                    ibusAddress.errorMsgList = new List<uMessage>();

                    if (string.Equals(ibusAddress.idoBase.address_type, MasterConstants.Address.Is_Local_Address))
                        ValidateAddressFieldsForLocal();
                    else
                        ValidateAddressFieldsForForeigner();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private void ValidateAddressFieldsForForeigner()
        {
            try
            {
            //    if (string.IsNullOrEmpty(ibusAddress.idoBase.address_type_value))
            //    {
            //        //Address Type can not be empty.
            //        AddAddressErrorMsg(301);
            //    }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.line_1))
                {
                    //Line 1 can not be empty.
                    AddAddressErrorMsg(302);
                }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.country_value))
                {
                    //Country can not be empty.
                    AddAddressErrorMsg(303);
                }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.province_state))
                {
                    //Province/State cannot be empty.
                    AddAddressErrorMsg(307);
                }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.island_district))
                {
                    //Island/District cannot be empty.
                    AddAddressErrorMsg(308);
                }

                //if (string.IsNullOrEmpty(ibusAddress.idoBase.location_country))
                //{
                //    //Location/Country cannot be empty.
                //    AddAddressErrorMsg(309);
                //}
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        private void ValidateAddressFieldsForLocal()
        {
            try
            {
                //if (string.IsNullOrEmpty(ibusAddress.idoBase.address_type_value))
                //{
                //    //Address Type can not be empty.
                //    AddAddressErrorMsg(301);
                //}

                if (string.IsNullOrEmpty(ibusAddress.idoBase.country_value))
                {
                    //Country can not be empty.
                    AddAddressErrorMsg(303);
                }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.line_1))
                {
                    //Line 1 can not be empty.
                    AddAddressErrorMsg(302);
                }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.province_value))
                {
                    //Province cannot be empty.
                    AddAddressErrorMsg(304);
                }

                if (string.IsNullOrEmpty(ibusAddress.idoBase.island_value))
                {
                    //Island cannot be empty.
                    AddAddressErrorMsg(305);
                }

               
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #endregion

        #region Open Address

        public void LoadAddressByAddressId()
        {
            try
            {
                if (ibusAddress != null && ibusAddress.idoBase != null &&
                    ibusAddress.idoBase.address_id > 0)
                {
                    DataSet ldtset = dlBase.SelectSP("APP_SP_LoadAddressDetails", new string[] { "@ADDRESS_ID" },
                        new object[] { ibusAddress.idoBase.address_id });
                    if (ldtset != null && ldtset.Tables != null && ldtset.Tables.Count > 0)
                    {
                        if (ldtset.Tables[0] != null && ldtset.Tables[0].Rows.Count > 0)
                        {
                            ibusAddress = blBase.GetList<busAddress>(ldtset.Tables[0]).FirstOrDefault();
                            foreach(DataRow ldataRow in ldtset.Tables[0].Rows)
                            {
                                if (ldataRow["TIKINA_NAME"] != DBNull.Value)
                                {
                                    ibusAddress.idoBase.tikina_description = Convert.ToString(ldataRow["TIKINA_NAME"]);
                                }
                                if (ldataRow["VILLAGE_NAME"] != DBNull.Value)
                                {
                                    ibusAddress.idoBase.city_village_description = Convert.ToString(ldataRow["VILLAGE_NAME"]);
                                }
                                if (ldataRow["PROVINCE_NAME"] != DBNull.Value)
                                {
                                    ibusAddress.idoBase.province_description = Convert.ToString(ldataRow["PROVINCE_NAME"]);
                                }
                                if (ldataRow["ISLAND_NAME"] != DBNull.Value)
                                {
                                    ibusAddress.idoBase.island_description = Convert.ToString(ldataRow["ISLAND_NAME"]);
                                }
                                if (ldataRow["DIVISION_NAME"] != DBNull.Value)
                                {
                                    ibusAddress.idoBase.division_description = Convert.ToString(ldataRow["DIVISION_NAME"]);
                                }

                                if (ldataRow["CITY_TOWN"] != DBNull.Value)
                                {
                                    ibusAddress.idoBase.city_town = Convert.ToString(ldataRow["CITY_TOWN"]);
                                }

                            }
                        }
                    }
                    else
                    {
                        //  Address Id does not exists.Please enter valid Address Id.
                        AddAddressErrorMsg(310);
                    }
                }
                else
                {
                    //Address Id can not be empty.
                    AddAddressErrorMsg(311);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public override busBase AfterOpen()
        {
            //GetCountryTypeByCountry();
            //LoadAllAddressDropdowns();
            iDLBase.UpdateConfigValueDescription();
            return base.AfterOpen();
        }

        #endregion

        public List<entDDLClass> GetAddressTypeByResidingAt(string aResidingAt)
        {

            try
            {
                if (!string.IsNullOrEmpty(aResidingAt))
                {
                    entConfigValue lentConfigValue = new entConfigValue();
                    lentConfigValue = AdminWrapper.GetConfigValueByConfigIdandConfigConst(MasterConstants.Address.Type.Address_Type_Id, aResidingAt);
                    List<entDDLClass> lstAddressType = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Type.Address_Type_Id, "MMM", aResidingAt);
                    return lstAddressType;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #region Delete Address
        public void DeleteAddressByAddressId()
        {
            try
            {
                if (ibusAddress != null && ibusAddress.idoBase != null && ibusAddress.idoBase.address_id > 0)
                {
                    LoadAddressByAddressId();
                    if (ibusAddress.errorMsgList == null || ibusAddress.errorMsgList.Count == 0)
                    {

                        if (HardDelete() >= 0)
                        {
                            // Set Info Message & return
                            // Selected Address has been deleted successfully
                            ibusAddress.infoMessge = ApplicationWrapper.GetuMessageByMessageNoForInfoMsgType(312);
                        }
                        else
                        {
                            // Error has been occured while deleting the Address. Please try after sometime.
                            AddAddressErrorMsg(313);
                        }
                    }
                }
                else
                {
                    //Address Id can not be empty.
                    AddAddressErrorMsg(311);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        #endregion

        #region Get Address By Address Id's

        public entAddressList GetAllAddressByAddressIds(string aAddressIds)
        {
            entAddressList lentAddressList = new entAddressList();
            try
            {
                if (!string.IsNullOrEmpty(aAddressIds))
                {
                    DataSet ldataSet = dlBase.SelectSP(MasterConstants.SP.GetAddressListByAddressIds, 
                        new string[] { "@AddressIds" }, new object[] { aAddressIds });
                    if (ldataSet?.Tables?[0]?.Rows?.Count > 0)
                    {
                        List<busAddress> lstAddress = blBase.GetList<busAddress>(ldataSet.Tables[0]) ?? new List<busAddress>();
                        foreach (var lbusAddress in lstAddress)
                        {
                            new blAddress(lbusAddress).GetCountryTypeByCountry();
                        }
                        lentAddressList = ibusAddress.GetentAddressList(lstAddress);
                    }
                }
                else
                {
                    // Address Id can not be empty.
                    AddAddressErrorMsg(311);
                    ApplicationWrapper.Messages.SetMessages(ibusAddress, lentAddressList);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
            return lentAddressList;
        }


        #endregion


        //public void LoadAllAddressDropdowns()
        //{
        //    try
        //    {
        //        // Need to Check Is Local Or Foreign
        //        if (ibusAddress.idoBase.address_type == MasterConstants.Address.Is_Local_Address)
        //        {
        //            ibusAddress.ientDDLCountry = GetAllCountryByType(MasterConstants.Address.Country_Type_National);

        //            if (!string.IsNullOrEmpty(ibusAddress.idoBase.country_value))
        //            {
        //                ibusAddress.ientDDLProvince = GetAllProvincesByCountry(ibusAddress.idoBase.country_value);
        //            }

        //            if (!string.IsNullOrEmpty(ibusAddress.idoBase.province_value))
        //            {
        //                ibusAddress.ientDDLIsland = GetAllIslandByProvince(ibusAddress.idoBase.province_value);
        //            }

        //            if (!string.IsNullOrEmpty(ibusAddress.idoBase.island_value))
        //            {
        //                ibusAddress.ientDDLLocation = GetAllLocationByIsland(ibusAddress.idoBase.island_value);
        //            }

        //            if (!string.IsNullOrEmpty(ibusAddress.idoBase.location_value))
        //            {
        //                ibusAddress.ientDDLMuncipality = GetAllMunicipalityByLocation(ibusAddress.idoBase.location_value);
        //            }
        //        }
        //        else
        //        {
        //            ibusAddress.ientDDLCountry = GetAllCountryByType(MasterConstants.Address.Country_Type_Foreign);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //        throw;
        //    }
        //}


        #region Load Address DDL's

        public List<entDDLClass> GetAllCountryByType(string aCountry_type)
        {
            try
            {
                if(!string.IsNullOrEmpty(aCountry_type))
                {
                    List<entDDLClass> lstDDLCountry = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Country_Id, MasterConstants.Address.Country_Type_Metadataname, aCountry_type);
                    return lstDDLCountry;
                }

                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public List<entDDLClass> GetAllProvincesByCountry(string aCountry)
        {
            try
            {
                if(!string.IsNullOrEmpty(aCountry))
                {
                    List<entDDLClass> lstProvince = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Province_Id, MasterConstants.Address.Country_Metadataname, aCountry);
                    return lstProvince;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public List<entDDLClass> GetAllIslandByProvince(string aProvince)
        {

            try
            {
                if (!string.IsNullOrEmpty(aProvince))
                {
                    List<entDDLClass> lstProvince = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Island_Id, MasterConstants.Address.Province_Metadataname, aProvince);
                    return lstProvince;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public List<entDDLClass> GetAllLocationByIsland(string aIsland)
        {

            try
            {
                if (!string.IsNullOrEmpty(aIsland))
                {
                    List<entDDLClass> lstProvince = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Location_Id, MasterConstants.Address.Island_Metadataname, aIsland);
                    return lstProvince;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public List<entDDLClass> GetAllTIkinaByProvince(string aProvince)
        {

            try
            {
                if (!string.IsNullOrEmpty(aProvince))
                {
                    List<entDDLClass> lstProvince = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Tikina_Id, MasterConstants.Address.Province_Metadataname, aProvince);
                    return lstProvince;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public List<entDDLClass> GetAllCity_VillagebyTikina(string aTinkia)
        {

            try
            {
                if (!string.IsNullOrEmpty(aTinkia))
                {
                    List<entDDLClass> lstProvince = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.City_or_Village_Id, MasterConstants.Address.Tikina_Metadataname, aTinkia);
                    return lstProvince;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public List<entDDLClass> GetAllMunicipalityByLocation(string aLocation)
        {

            try
            {
                if (!string.IsNullOrEmpty(aLocation))
                {
                    List<entDDLClass> lstProvince = AdminDDLWrapper.GetAndConvertAllConfigValuesToentDDLClassByConfigIdAndMetadataNameAndValue(MasterConstants.Address.Municipality_Id, MasterConstants.Address.Location_Metadataname, aLocation);
                    return lstProvince;
                }
                return new List<entDDLClass>();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


        #endregion



        public void GetCountryTypeByCountry()
        {
            try
            {
                if(ibusAddress != null && ibusAddress.idoBase != null && 
                    !string.IsNullOrEmpty(ibusAddress.idoBase.country_value))
                {
                     ibusAddress.idoBase.country_type = AdminWrapper.GetMetadataValueBasedonMetadataName(MasterConstants.Address.Country_Id,
                        ibusAddress.idoBase.country_value, MasterConstants.Address.Country_Type_Metadataname);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }








        private void LoadOldColumnValues()
        {
            try
            {
                if (ibusAddress.idoBase.iOldColumnValues != null &&
              ibusAddress.idoBase.iOldColumnValues.Count > 0)
                {
                    int i_previous_update_seq = 0;
                    int.TryParse(ApplicationWrapper.GetOldColumnValue(ibusAddress.idoBase.iOldColumnValues["UPDATE_SEQ"]), out i_previous_update_seq);
                    ibusAddress.idoBase.previous_update_seq = i_previous_update_seq;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        


        public void AddAddressErrorMsg(int aMessageNo)
        {
            try
            {
                uMessage luMessage = ApplicationWrapper.GetuMessageByMessageNoForErrorMsgType(aMessageNo);

                if (ibusAddress.errorMsgList == null)
                    ibusAddress.errorMsgList = new List<uMessage>();

                ibusAddress.errorMsgList.Add(luMessage);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public DataSet LoadMasterAddress()
        {
            DataSet ldataSet = new DataSet();

            ldataSet = dlBase.SelectSP("APP_SP_LoadMasterAddress",
                      new string[] {  }, new object[] {  });
            if (ldataSet?.Tables?[0]?.Rows?.Count > 0)
            {
                return ldataSet;                               
            }
            return ldataSet;
        }

        public entDDL LoadDivision(DataTable dataTable)
        {
            entDDL lentDDL = new entDDL();
            lentDDL.Key = "DDLDivision";
            try
            {
                if (dataTable != null)
                {                    
                    DataTable Division = dataTable;

                    if (Division != null && Division.Rows.Count > 0)
                    {

                        foreach (DataRow rw in Division.Rows)
                        {
                            entDDLClass lentDDLClass = new entDDLClass();


                            if (rw["M_DIVISION_ID"] != DBNull.Value)
                            {
                                lentDDLClass.Id = Convert.ToInt64(rw["M_DIVISION_ID"]);
                            }

                            if (rw["DIVISION_NAME"] != DBNull.Value)
                            {
                                lentDDLClass.Description = Convert.ToString(rw["DIVISION_NAME"]);
                            }
                            lentDDL.Value.Add(lentDDLClass);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return lentDDL;            
        }

        public entDDL LoadProvince(DataTable dataTable)
        {
            entDDL lentDDL = new entDDL();
            lentDDL.Key = "DDLProvince";

            try
            {
                if (dataTable != null)
                {
                    DataTable Province = dataTable;

                    if (Province != null && Province.Rows.Count > 0)
                    {

                        foreach (DataRow rw in Province.Rows)
                        {
                            entDDLClass lentDDLClass = new entDDLClass();

                            if (rw["M_PROVINCE_ID"] != DBNull.Value)
                            {
                                lentDDLClass.Id = Convert.ToInt64(rw["M_PROVINCE_ID"]);
                            }

                            if (rw["PROVINCE_NAME"] != DBNull.Value)
                            {
                                lentDDLClass.Description = Convert.ToString(rw["PROVINCE_NAME"]);
                            }
                            lentDDL.Value.Add(lentDDLClass);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentDDL;
        }

        public entDDL LoadTikina(DataTable dataTable)
        {
            entDDL lentDDL = new entDDL();
            lentDDL.Key = "DDLTikina";

            try
            {
                if (dataTable != null)
                {
                    DataTable Tikina = dataTable;

                    if (Tikina != null && Tikina.Rows.Count > 0)
                    {

                        foreach (DataRow rw in Tikina.Rows)
                        {
                            entDDLClass lentDDLClass = new entDDLClass();


                            if (rw["M_TIKINA_ID"] != DBNull.Value)
                            {
                                lentDDLClass.Id = Convert.ToInt64(rw["M_TIKINA_ID"]);
                            }

                            if (rw["TIKINA_NAME"] != DBNull.Value)
                            {
                                lentDDLClass.Description = Convert.ToString(rw["TIKINA_NAME"]);
                            }
                            lentDDL.Value.Add(lentDDLClass);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentDDL;
        }

        public entDDL LoadVillage(DataTable dataTable)
        {
            entDDL lentDDL = new entDDL();
            lentDDL.Key = "DDLVillage";

            try
            {
                if (dataTable != null)
                {
                    DataTable Village = dataTable;

                    if (Village != null && Village.Rows.Count > 0)
                    {

                        foreach (DataRow rw in Village.Rows)
                        {
                            entDDLClass lentDDLClass = new entDDLClass();


                            if (rw["M_VILLAGE_ID"] != DBNull.Value)
                            {
                                lentDDLClass.Id = Convert.ToInt64(rw["M_VILLAGE_ID"]);
                            }

                            if (rw["VILLAGE_NAME"] != DBNull.Value)
                            {
                                lentDDLClass.Description = Convert.ToString(rw["VILLAGE_NAME"]);
                            }
                            lentDDL.Value.Add(lentDDLClass);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentDDL;
        }
    }
}
