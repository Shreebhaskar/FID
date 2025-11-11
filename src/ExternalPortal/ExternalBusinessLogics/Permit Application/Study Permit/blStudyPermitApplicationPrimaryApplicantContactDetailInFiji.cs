using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantContactDetailInFiji : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantContactDetailInFiji(busStudyPermitApplicationPrimaryApplicantContactDetailInFiji abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji) : base(abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantContactDetailInFiji ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> DeleteStudyPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji != null && ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_contact_detail_in_fiji_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_detail_id;

                    if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lExternalServiceLogics.DeleteAddress(ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id);
                    }

                    HardDelete();
                    lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = LoadStudyPermitApplicationPrimaryApplicantContactDetailInFiji(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji;
        }

        public void OpenStudyPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_contact_detail_in_fiji_id > 0)
                {
                    Open();

                    if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id > 0)
                    {
                        ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress = OpenAddress(ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> SaveStudyPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList = new List<uMessage>();
            List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji != null && ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList != null || ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Count == 0)
                    {
                        ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress = SavePrimaryApplicantAddress(ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress);
                        if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress.AddressId > 0)
                        {
                            ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id = ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress.AddressId;

                            if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList == null || ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Count == 0)
                            {
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                        }
                        if (ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = LoadStudyPermitApplicationPrimaryApplicantContactDetailInFiji(ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.study_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji;
        }

        private List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> LoadStudyPermitApplicationPrimaryApplicantContactDetailInFiji(long study_permit_application_primary_applicant_detail_id)
        {
            List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = dlBase.Select<busStudyPermitApplicationPrimaryApplicantContactDetailInFiji>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji != null && lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
                {
                    foreach (var obj in lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
                    {
                        if (obj.idoBase.contact_person_residential_address_id > 0)
                        {
                            obj.ientResidentialAddress = OpenAddress(obj.idoBase.contact_person_residential_address_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantContactDetailInFiji;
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
