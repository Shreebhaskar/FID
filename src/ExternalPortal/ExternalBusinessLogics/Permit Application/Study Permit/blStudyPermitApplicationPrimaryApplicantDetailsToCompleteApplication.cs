using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication) : base(abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication { get; private set; }

        public List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> DeleteStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_details_to_complete_application_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_detail_id;

                    if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lExternalServiceLogics.DeleteAddress(ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId);
                    }

                    HardDelete();
                    lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = LoadStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
        }

        public void OpenStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_details_to_complete_application_id > 0)
                {
                    Open();

                    if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.address_id > 0)
                    {
                        ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress = OpenAddress(ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> SaveStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication()
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList = new List<uMessage>();
            List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList != null || ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList.Count == 0)
                    {
                        ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress = SavePrimaryApplicantAddress(ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress);
                        if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId > 0)
                        {
                            ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.address_id = ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.ientAddress.AddressId;

                            if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList == null || ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.errorMsgList.Count == 0)
                            {
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                        }
                        if (ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = LoadStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase.study_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
        }

        private List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> LoadStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(long study_permit_application_primary_applicant_detail_id)
        {
            List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication> lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = new List<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>();
            try
            {
                lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = dlBase.Select<busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication != null && lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.Count > 0)
                {
                    foreach (var obj in lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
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

            return lstbusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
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

        internal entAddress SavePrimaryApplicantAddress(entAddress aentAddress)
        {
            try
            {
                if (aentAddress != null)
                {
                    blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(new busPermitApplication());
                    aentAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.permit_primary_applicant;
                    aentAddress = lblStudyPermitApplication.SaveAddress(aentAddress);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex.Message);
                throw ex;
            }
            return aentAddress;
        }
    }
}
