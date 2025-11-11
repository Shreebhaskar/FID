using ApplicationConstants;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade) : base(abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade { get; private set; }

       
        public List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> DeleteStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_residential_address_of_decade_id > 0)
                {
                    Open();
                    long studyPermitPrimaryApplicantId = ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_detail_id;

                    if(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lExternalServiceLogics.DeleteAddress(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id);
                    }
                    if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id > 0)
                    {
                        PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                        lExternalServiceLogics.DeleteAddress(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id);
                    }

                    HardDelete();
                    lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = LoadStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(studyPermitPrimaryApplicantId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }

        public void OpenStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase != null && ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_residential_address_of_decade_id > 0)
                {
                    Open();

                    if(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id > 0)
                    {
                        ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = OpenAddress(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id);
                    }
                    else
                    {
                        ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = new entAddress();
                    }

                    if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id > 0)
                    {
                        ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = OpenAddress(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id);
                    }
                    else
                    {
                        ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = new entAddress();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> SaveStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade()
        {
            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList = new List<uMessage>();
            List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade != null && ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase != null)
                {
                    //ValidateMandatoryFields();
                    if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList != null || ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList.Count == 0)
                    {
                        if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress != null && ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.from_date != null)
                        {
                            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = SavePrimaryApplicantAddress(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress);

                            if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress.AddressId > 0)
                            {
                                ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.residential_address_id = ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress.AddressId;
                            }
                        }
                        else
                        {
                            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientResidentialAddress = new entAddress();
                        }
                        if(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress != null && ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_from_date != null)
                        {
                            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = SavePrimaryApplicantAddress(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress);

                            if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress.AddressId > 0)
                            {
                                ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.spouse_address_id = ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress.AddressId;
                            }
                        }
                        else
                        {
                            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.ientSpouseAddress = new entAddress();
                        }
                        if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList == null || ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.errorMsgList.Count == 0)
                        {
                            Save();
                        }
                        if (ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_detail_id > 0)
                        {
                            lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = LoadStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase.study_permit_application_primary_applicant_detail_id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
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

        private List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> LoadStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(long study_permit_application_primary_applicant_detail_id)
        {
            List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade> lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = new List<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>();
            try
            {
                lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = dlBase.Select<busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade>(new string[] { "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID" },
                     new string[] { "=" }, new object[] { study_permit_application_primary_applicant_detail_id }).ToList();

                if(lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade != null && lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.Count > 0)
                {
                    foreach(var obj in lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
                    {
                        if(obj.idoBase.residential_address_id > 0)
                        {
                            obj.ientResidentialAddress = OpenAddress(obj.idoBase.residential_address_id);
                        }
                        else
                        {
                            obj.ientResidentialAddress = new entAddress();
                        }
                        if(obj.idoBase.spouse_address_id > 0)
                        {
                            obj.ientSpouseAddress = OpenAddress(obj.idoBase.spouse_address_id);
                        }
                        else
                        {
                            obj.ientSpouseAddress = new entAddress();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

            return lstbusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
        }
    
    }
}
