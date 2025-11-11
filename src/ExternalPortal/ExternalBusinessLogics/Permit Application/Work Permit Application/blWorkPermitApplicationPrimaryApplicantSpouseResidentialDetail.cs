using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalServiceLogics;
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
    public class blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail : blBase
    {
        public blWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail) : base(abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail> lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new List<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail>();
            try
            {
                if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail != null && ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase != null && ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.work_permit_application_primary_applicant_spouse_residential_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail>(new string[] { "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.work_permit_application_primary_applicant_detail_id }).ToList();
                    foreach (var Spouse in lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
                    {
                        if (Spouse.idoBase.primary_applicant_address_id > 0)
                        {
                            Spouse.ientPrimaryApplicantAddress = new srvMasterServiceUtility().OpenPortalAddress(Spouse.idoBase.primary_applicant_address_id);
                        }

                        if (Spouse.idoBase.spouse_address_id > 0)
                        {
                            Spouse.ientSpouseAddress = new srvMasterServiceUtility().OpenPortalAddress(Spouse.idoBase.spouse_address_id);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail;
        }

        public void SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            try
            {
                ValidateCommonWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailSave(ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, 0);
                ValidateMandatoryFieldsOfWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailSave(ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, 0);
                if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList == null || ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList.Count == 0)
                {
                    if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail != null && ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase != null && (
                    ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null || ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress != null))
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();

                        if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null)
                        {
                            ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                            ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress = lExternalServiceLogics.SavePortalAddress(ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress);
                            if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null && ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.AddressId > 0)
                            {
                                ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_address_id = ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.AddressId;
                            }
                        }
                        if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress != null)
                        {
                            lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                            ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress = lExternalServiceLogics.SavePortalAddress(ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress);
                            if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress != null && ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.AddressId > 0)
                            {
                                ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.spouse_address_id = ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.AddressId;
                            }
                        }
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateCommonWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailSave(busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, int criminaloffencecount)
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void ValidateMandatoryFieldsOfWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailSave(busWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, int residentialaddresscount)
        {
            try
            {
                ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList = new List<uMessage>();

                if (ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null &&
                   !string.IsNullOrWhiteSpace(ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.CityTown))
                {

                    string for_residential_address = "In Residential address List - ";
                    if (lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_from_date == null || lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_from_date == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            errorMsg = string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.from_date_name);
                        }
                        errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                        ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + residentialaddresscount + ',' + errorMsg });
                    }
                    if (lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_to_date == null || lbusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_to_date == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            errorMsg = string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.to_date_name);
                        }
                        ibusWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + residentialaddresscount + ',' + errorMsg });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    
    
    }
}
