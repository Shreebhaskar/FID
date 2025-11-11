using AdminUtility;
using ApplicationConstants;
using ApplicationUtility;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using InternalServiceLogics;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistrationContacts : blBase
    {
        public blInstitutionRegistrationContacts(busInstitutionRegistrationContacts abusInstitutionRegistrationContacts) : base(abusInstitutionRegistrationContacts)
        {
            ibusInstitutionRegistrationContacts = abusInstitutionRegistrationContacts;
            iDLBase = new dlBase(abusInstitutionRegistrationContacts.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationContacts ibusInstitutionRegistrationContacts { get; private set; }

        public void SaveInstitutionRegistrationPrimaryContact()
        {
            try
            {
                if (ibusInstitutionRegistrationContacts != null && ibusInstitutionRegistrationContacts.idoBase != null)
                {
                    ValidateEnteredContactdetails();

                    CheckIfEntereddetailsAlreadyintheSystem();

                    if (ibusInstitutionRegistrationContacts.errorMsgList == null || ibusInstitutionRegistrationContacts.errorMsgList.Count == 0)
                    {
                        //if (!string.Equals(ibusInstitutionRegistrationContacts.idoBase.contact_designation, InstitutionRegistrationConstants.Contacts.Primary_Contact_Description))
                        //{
                        //    ibusInstitutionRegistrationContacts.idoBase.contact_designation = InstitutionRegistrationConstants.Contacts.Primary_Contact_Description;
                        //}

                        Save();

                        SavePrimaryContactAddress();

                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        private void SavePrimaryContactAddress()
        {
            try
            {
                if(ibusInstitutionRegistrationContacts.ientAddress != null)
                {
                    ibusInstitutionRegistrationContacts.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusInstitutionRegistrationContacts.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Institution_Registration_Primary_Contact;

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusInstitutionRegistrationContacts.ientAddress = lInternalServiceLogic.SavePortalAddress(ibusInstitutionRegistrationContacts.ientAddress);

                    if (ibusInstitutionRegistrationContacts.ientAddress != null && ibusInstitutionRegistrationContacts.ientAddress.AddressId > 0 &&
                       ibusInstitutionRegistrationContacts.ientAddress.UpdateSeq == 0)
                    {
                        ibusInstitutionRegistrationContacts.idoBase.contact_address_id = ibusInstitutionRegistrationContacts.ientAddress.AddressId;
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

        private void CheckIfEntereddetailsAlreadyintheSystem()
        {
            try
            {
                if (ibusInstitutionRegistrationContacts.errorMsgList == null || ibusInstitutionRegistrationContacts.errorMsgList.Count == 0)
                {
                    CheckPrimaryContactEmailifAlreadyExists();

                    CheckPrimaryContactContactNumberifAlreadyExists();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckPrimaryContactContactNumberifAlreadyExists()
        {
            try
            {
                //cdoInstitutionRegistrationContacts cdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistrationContacts>(
                //    new string[] { "CONTACT_PHONE_NUMBER", "INSTITUTION_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusInstitutionRegistrationContacts.idoBase.contact_phone_number, ibusInstitutionRegistrationContacts.idoBase.institution_registration_contact_id }
                //    ).FirstOrDefault();

                string quert = @"select ec.* from APP_INSTITUTION_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_INSTITUTION_REGISTRATION er with(nolock) on  ec.INSTITUTION_REGISTRATION_ID = er.INSTITUTION_REGISTRATION_ID
                                where ec.CONTACT_PHONE_NUMBER = @CONTACT_PHONE_NUMBER and ec.INSTITUTION_REGISTRATION_CONTACT_ID != @INSTITUTION_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busInstitutionRegistrationContacts cdoInstitutionRegistration = dlBase.Select<busInstitutionRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_PHONE_NUMBER", "@INSTITUTION_REGISTRATION_CONTACT_ID" },
                   new object[] { ibusInstitutionRegistrationContacts.idoBase.contact_phone_number, ibusInstitutionRegistrationContacts.idoBase.institution_registration_contact_id }
                   ).FirstOrDefault();

                if (cdoInstitutionRegistration != null && cdoInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistrationContacts.errorMsgList == null)
                        ibusInstitutionRegistrationContacts.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010);// Entered Phone Number already used by another Institution Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckPrimaryContactEmailifAlreadyExists()
        {
            try
            {
                //cdoInstitutionRegistrationContacts cdoInstitutionRegistration = dlBase.Select<cdoInstitutionRegistrationContacts>(
                //    new string[] { "CONTACT_MAIL_ID", "INSTITUTION_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusInstitutionRegistrationContacts.idoBase.contact_mail_id, ibusInstitutionRegistrationContacts.idoBase.institution_registration_contact_id }
                //    ).FirstOrDefault();

                string quert = @"select ec.* from APP_INSTITUTION_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_INSTITUTION_REGISTRATION er with(nolock) on  ec.INSTITUTION_REGISTRATION_ID = er.INSTITUTION_REGISTRATION_ID
                                where ec.CONTACT_MAIL_ID = @CONTACT_MAIL_ID and ec.INSTITUTION_REGISTRATION_CONTACT_ID != @INSTITUTION_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busInstitutionRegistrationContacts cdoInstitutionRegistration = dlBase.Select<busInstitutionRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_MAIL_ID", "@INSTITUTION_REGISTRATION_CONTACT_ID" },
                   new object[] { ibusInstitutionRegistrationContacts.idoBase.contact_mail_id, ibusInstitutionRegistrationContacts.idoBase.institution_registration_contact_id }
                   ).FirstOrDefault();

                if (cdoInstitutionRegistration != null && cdoInstitutionRegistration.idoBase.institution_registration_id > 0)
                {
                    if (ibusInstitutionRegistrationContacts.errorMsgList == null)
                        ibusInstitutionRegistrationContacts.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2011);// Entered Email already used by another Institution Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ValidateEnteredContactdetails()
        {
            try
            {
                if (ibusInstitutionRegistrationContacts.errorMsgList == null)
                    ibusInstitutionRegistrationContacts.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContacts.idoBase.contact_first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5012);//Contact First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContacts.idoBase.contact_sur_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5013);//Contact SurName can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContacts.idoBase.contact_mail_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5014);//Contact Mail Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContacts.idoBase.contact_phone_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5015);//Contact Phone Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationContacts.idoBase.contact_designation))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5016);//Contact Designation can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusInstitutionRegistrationContacts.errorMsgList.Add(luMessage);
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
                ibusInstitutionRegistrationContacts.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusInstitutionRegistrationContacts.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusInstitutionRegistrationContacts.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusInstitutionRegistrationContacts.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusInstitutionRegistrationContacts.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusInstitutionRegistrationContacts.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;

                return ibusInstitutionRegistrationContacts.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }      
    }
}
