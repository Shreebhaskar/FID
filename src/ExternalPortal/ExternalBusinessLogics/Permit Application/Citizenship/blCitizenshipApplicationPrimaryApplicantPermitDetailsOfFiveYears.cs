using ApplicationConstants;
using ApplicationObjects;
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
    public class blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears : blBase
    {
        public blCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears(busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears) : base(abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
        {
            ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
            iDLBase = new dlBase(abusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        [DataMember]
        public busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears { get; private set; }

        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> DeleteCitizenshipApplicantPermitDetailsOfFiveYears()
        {
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id > 0)
                {
                    Open();
                    long PermitPrimaryApplicantId = ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_detail_id;

                    HardDelete();
                    lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = LoadCitizenshipApplicantPermitDetailsOfFiveYears(PermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }

        public void OpenCitizenshipApplicantPermitDetailsOfFiveYears()
        {

            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id > 0)
                {
                    Open();

                    if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.address_id > 0)
                    {
                        ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress = OpenAddress(ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> SaveCitizenshipApplicantPermitDetailsOfFiveYears()
        {
            ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.errorMsgList = new List<uMessage>();
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            try
            {
                if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears != null && ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.errorMsgList != null || ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.errorMsgList.Count == 0)
                    {
                       


                        ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress = SavePrimaryApplicantAddress(ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress);


                        if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress.AddressId > 0)
                        {
                            ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.address_id = ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress.AddressId;
                        }
                        else
                        {
                            ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.ientResidentialAddress = new Master.Entity.entAddress();
                        }
                        Save();

                        if (ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_permit_details_of_five_years_id > 0)
                        {
                            lstibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = LoadCitizenshipApplicantPermitDetailsOfFiveYears(ibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears.idoBase.citizenship_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstibusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }

        public List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> LoadCitizenshipApplicantPermitDetailsOfFiveYears(long citizenship_application_primary_applicant_detail_id)
        {
            List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears> lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = new List<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>();
            try
            {
                lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = dlBase.Select<busCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears>(new string[] { "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { citizenship_application_primary_applicant_detail_id }).ToList();

                foreach(var obj in lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
                {
                    if (obj.idoBase.address_id > 0)
                    {
                        obj.ientResidentialAddress = OpenAddress(obj.idoBase.address_id);
                    }
                    else
                    {
                        obj.ientResidentialAddress = new entAddress();
                    }
                }

                
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears;
        }

        internal entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                    aentAddress = SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }

        public entAddress SaveAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    aentAddress = lExternalServiceLogics.SavePortalAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return aentAddress;
        }

        public entAddress OpenAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lPortalRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
