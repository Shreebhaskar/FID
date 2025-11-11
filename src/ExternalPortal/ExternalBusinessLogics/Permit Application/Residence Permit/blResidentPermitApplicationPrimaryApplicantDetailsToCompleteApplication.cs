using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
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
    public class blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication abusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication) : base(abusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = abusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication { get; private set; }
        public List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> SaveResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList.Count == 0)
                    {
                        ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress = SavePrimaryApplicantAddress(ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress);
                        if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId > 0)
                        {
                            ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.address_id = Convert.ToInt32(ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId);

                            if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList == null || ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList.Count == 0)
                            {
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                        }
                        if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = LoadResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
        }
        internal entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(new busPermitApplication());
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                    aentAddress = lblResidentPermitApplication.SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }
        private List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> LoadResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(long study_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = dlBase.Select<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
                    {
                        if (obj.idoBase.address_id > 0)
                        {
                            obj.ientAddress = OpenAddress(obj.idoBase.address_id);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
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
        public void OpenResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_details_to_complete_application_id > 0)
                {
                    Open();

                    if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.address_id > 0)
                    {
                        ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress = OpenAddress(ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> DeleteResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_details_to_complete_application_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.resident_permit_application_primary_applicant_detail_id;

                    if (ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lExternalServiceLogics.DeleteAddress(ibusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId);
                    }

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = LoadResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
        }

    }
}
