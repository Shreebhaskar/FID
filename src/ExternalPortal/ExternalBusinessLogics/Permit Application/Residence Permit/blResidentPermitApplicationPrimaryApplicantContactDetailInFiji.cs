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
    public class blResidentPermitApplicationPrimaryApplicantContactDetailInFiji : blBase
    {
        public blResidentPermitApplicationPrimaryApplicantContactDetailInFiji(busResidentPermitApplicationPrimaryApplicantContactDetailInFiji abusResidentPermitApplicationPrimaryApplicantContactDetailInFiji) : base(abusResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = abusResidentPermitApplicationPrimaryApplicantContactDetailInFiji;
            iDLBase = new dlBase(abusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationPrimaryApplicantContactDetailInFiji ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji { get; private set; }
        public List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> SaveResidentPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList = new List<uMessage>();
            List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji != null && ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList != null || ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Count == 0)
                    {
                        ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress = SavePrimaryApplicantAddress(ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress);
                        if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress.AddressId > 0)
                        {
                            ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id = Convert.ToInt32(ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress.AddressId);

                            if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList == null || ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.errorMsgList.Count == 0)
                            {
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                        }
                        if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = LoadResidentPermitApplicationPrimaryApplicantContactDetailInFiji(ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji;
        }
        private List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> LoadResidentPermitApplicationPrimaryApplicantContactDetailInFiji(long study_permit_application_primary_applicant_detail_id)
        {
            List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = dlBase.Select<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>(new string[] { "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();

                if (lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji != null && lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.Count > 0)
                {
                    foreach (var obj in lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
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

            return lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji;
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
        public void OpenResidentPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_contact_detail_in_fiji_id > 0)
                {
                    Open();

                    if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id > 0)
                    {
                        ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.ientResidentialAddress = OpenAddress(ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> DeleteResidentPermitApplicationPrimaryApplicantContactDetailInFiji()
        {
            List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji> lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = new List<busResidentPermitApplicationPrimaryApplicantContactDetailInFiji>();
            try
            {
                if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji != null && ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase != null && ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_contact_detail_in_fiji_id > 0)
                {
                    Open();
                    long ResidentPermitPrimaryApplicantId = ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.resident_permit_application_primary_applicant_detail_id;

                    if (ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lExternalServiceLogics.DeleteAddress(ibusResidentPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase.contact_person_residential_address_id);
                    }

                    HardDelete();
                    lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji = LoadResidentPermitApplicationPrimaryApplicantContactDetailInFiji(ResidentPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusResidentPermitApplicationPrimaryApplicantContactDetailInFiji;
        }


    }
}
