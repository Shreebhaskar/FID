using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationPrimaryApplicantSpouseResidentialDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantSpouseResidentialDetail ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantSpouseResidentialDetail(busExemptionApplicationPrimaryApplicantSpouseResidentialDetail abusExemptionApplicationPrimaryApplicantSpouseResidentialDetail) : base(abusExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = abusExemptionApplicationPrimaryApplicantSpouseResidentialDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase);
        }
        public void SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            try
            {
                ValidateCommonExemptionApplicationPrimaryApplicantSpouseResidentialDetailSave(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail, 0);
                ValidateMandatoryFieldsOfExemptionApplicationPrimaryApplicantSpouseResidentialDetailSave(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail, 0);
                if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList == null || ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList.Count == 0)
                {
                    if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail != null && ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase != null && (
                    ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null || ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress != null))
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();

                        if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null)
                        {
                            ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                            ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress = lExternalServiceLogics.SavePortalAddress(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress);
                            if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null && ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.AddressId > 0)
                            {
                                ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_address_id = ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.AddressId;
                            }
                        }
                        if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress != null)
                        {
                            lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                            ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress = lExternalServiceLogics.SavePortalAddress(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress);
                            if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress != null && ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.AddressId > 0)
                            {
                                ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.spouse_address_id = ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientSpouseAddress.AddressId;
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


        private void ValidateCommonExemptionApplicationPrimaryApplicantSpouseResidentialDetailSave(busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail, int criminaloffencecount)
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

        private void ValidateMandatoryFieldsOfExemptionApplicationPrimaryApplicantSpouseResidentialDetailSave(busExemptionApplicationPrimaryApplicantSpouseResidentialDetail lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail, int residentialaddresscount)
        {
            try
            {
                ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList = new List<uMessage>();

                if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress != null &&
                   !string.IsNullOrWhiteSpace(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.ientPrimaryApplicantAddress.CityTown))
                {

                    string for_residential_address = "In Exemption address List - ";
                    if (lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_from_date == null || lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_from_date == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            errorMsg = string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.from_date_name);
                        }
                        errorMsg = errorMsg.Remove(errorMsg.Length - 1);
                        ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + residentialaddresscount + ',' + errorMsg });
                    }
                    if (lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_to_date == null || lbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.primary_applicant_to_date == DateTime.MinValue)
                    {
                        string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1523);
                        if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("{0}"))
                        {
                            errorMsg = string.Format(errorMsg, PermitApplicationConstants.MandatoryValidationName.to_date_name);
                        }
                        ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = for_residential_address + residentialaddresscount + ',' + errorMsg });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail> DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail> lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new List<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail>();
            try
            {
                if (ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail != null && ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase != null && ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.exemption_application_primary_applicant_spouse_residential_detail_id > 0)
                {
                    Open();
                    HardDelete();
                    lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = dlBase.Select<busExemptionApplicationPrimaryApplicantSpouseResidentialDetail>(new string[] { "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase.exemption_application_primary_applicant_detail_id }).ToList();
                    foreach (var Spouse in lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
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
            return lstbusExemptionApplicationPrimaryApplicantSpouseResidentialDetail;
        }


    }
}
