using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationOverseasEmployerDetail : blBase
    {
        public blWorkPermitApplicationOverseasEmployerDetail(busWorkPermitApplicationOverseasEmployerDetail abusWorkPermitApplicationOverseasEmployerDetail) : base(abusWorkPermitApplicationOverseasEmployerDetail)
        {
            ibusWorkPermitApplicationOverseasEmployerDetail = abusWorkPermitApplicationOverseasEmployerDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationOverseasEmployerDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationOverseasEmployerDetail ibusWorkPermitApplicationOverseasEmployerDetail { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveWorkPermitApplicationOverseasEmployerDetail()
        {
            try
            {
                if(ibusWorkPermitApplicationOverseasEmployerDetail != null && ibusWorkPermitApplicationOverseasEmployerDetail.idoBase != null)
                {
                    if (ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress != null)
                    {
                        ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress = SetDefaultValuesBasedOnAddressType();
                        ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Employer;
                        srvMasterServiceUtility lsrvMasterServiceUtility = new srvMasterServiceUtility();
                        ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress=lsrvMasterServiceUtility.SavePortalAddress(ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress);

                        ibusWorkPermitApplicationOverseasEmployerDetail.idoBase.organization_address_id = ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.AddressId;
                    }
                    Save();
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress SetDefaultValuesBasedOnAddressType()
        {
            try
            {
                //entAddress lentAddress = new entAddress();

                ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.CountryId = MasterConstants.nationality_id;
                ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;
                //ientAddress.AddressTypeId = MasterConstants.Address.Type.Address_Type_Id;
                //ientAddress.CountryId = MasterConstants.Address.Country_Id;
                //ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                //ientAddress.IslandId = MasterConstants.Address.Island_Id;
                //ientAddress.LocationId = MasterConstants.Address.Location_Id;
                //ientAddress.MunicipalityId = MasterConstants.Address.Municipality_Id;
                //ientAddress.AddressType = MasterConstants.Address.Is_Local_Address;


                //if (string.Equals(ientAddress.IsForeigner,CommonConstants.Common.Is_Foreigner))
                //{
                //    ientAddress.MunicipalityValue = string.Empty;
                //    ientAddress.LocationValue = string.Empty;
                //    ientAddress.IslandValue = string.Empty;
                //    ientAddress.ProvinceValue = string.Empty;
                //}
                //else if (string.Equals(ientAddress.IsForeigner, CommonConstants.Common.Is_Local))
                //{
                //    ientAddress.MunicipalityCity = string.Empty;
                //    ientAddress.LocationCountry = string.Empty;
                //    ientAddress.IslandDistrict = string.Empty;
                //    ientAddress.ProvinceState = string.Empty;
                //    ientAddress.Country = string.Empty;
                //}

                return ibusWorkPermitApplicationOverseasEmployerDetail.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
