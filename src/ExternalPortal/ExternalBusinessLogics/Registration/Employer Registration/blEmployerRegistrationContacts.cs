using AdminUtility;
using ApplicationConstants;
using ApplicationUtility;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Galaxy.BaseObjects;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistrationContacts : blBase
    {
        public blEmployerRegistrationContacts(busEmployerRegistrationContacts abusEmployerRegistrationContacts) : base(abusEmployerRegistrationContacts)
        {
            ibusEmployerRegistrationContacts = abusEmployerRegistrationContacts;
            iDLBase = new dlBase(abusEmployerRegistrationContacts.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationContacts ibusEmployerRegistrationContacts { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveEmployerRegistrationPrimaryContact()
        {
            try
            {
                if (ibusEmployerRegistrationContacts != null && ibusEmployerRegistrationContacts.idoBase != null)
                {
                    ValidateEnteredContactdetails();

                    CheckIfEntereddetailsAlreadyintheSystem();

                    if (ibusEmployerRegistrationContacts.errorMsgList == null || ibusEmployerRegistrationContacts.errorMsgList.Count == 0)
                    {
                        //if (!string.Equals(ibusEmployerRegistrationContacts.idoBase.contact_designation, EmployerRegistrationConstants.Contacts.Primary_Contact_Description))
                        //{
                        //    ibusEmployerRegistrationContacts.idoBase.contact_designation = EmployerRegistrationConstants.Contacts.Primary_Contact_Description;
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
                if(ibusEmployerRegistrationContacts.ientAddress != null)
                {
                    ibusEmployerRegistrationContacts.ientAddress = SetDefaultValuesBasedOnAddressType();
                    ibusEmployerRegistrationContacts.ientAddress.ReferenceTypeValue = MasterConstants.Address.ReferenceType.Employer_Registration_Primary_Contact;

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusEmployerRegistrationContacts.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusEmployerRegistrationContacts.ientAddress);

                    if (ibusEmployerRegistrationContacts.ientAddress != null && ibusEmployerRegistrationContacts.ientAddress.AddressId > 0 &&
                       ibusEmployerRegistrationContacts.ientAddress.UpdateSeq == 0)
                    {
                        ibusEmployerRegistrationContacts.idoBase.contact_address_id = ibusEmployerRegistrationContacts.ientAddress.AddressId;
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
                if (ibusEmployerRegistrationContacts.errorMsgList == null || ibusEmployerRegistrationContacts.errorMsgList.Count == 0)
                {
                    CheckPrimaryContactEmailifAlreadyExists();

                    //CheckPrimaryContactContactNumberifAlreadyExists();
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
                if (ibusEmployerRegistrationContacts.errorMsgList == null)
                    ibusEmployerRegistrationContacts.errorMsgList = new List<uMessage>();
                //cdoEmployerRegistrationContacts cdoEmployerRegistration = dlBase.Select<cdoEmployerRegistrationContacts>(
                //    new string[] { "CONTACT_PHONE_NUMBER", "EMPLOYER_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmployerRegistrationContacts.idoBase.contact_phone_number, ibusEmployerRegistrationContacts.idoBase.employer_registration_contact_id }
                //    ).FirstOrDefault();

                string quert = @"select ec.* from APP_EMPLOYER_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_EMPLOYER_REGISTRATION er with(nolock) on  ec.EMPLOYER_REGISTRATION_ID = er.EMPLOYER_REGISTRATION_ID
                                where ec.CONTACT_PHONE_NUMBER = @CONTACT_PHONE_NUMBER and ec.EMPLOYER_REGISTRATION_CONTACT_ID != @EMPLOYER_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busEmployerRegistrationContacts cdoEmployerRegistration = dlBase.Select<busEmployerRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_PHONE_NUMBER", "@EMPLOYER_REGISTRATION_CONTACT_ID" },
                   new object[] { ibusEmployerRegistrationContacts.idoBase.contact_phone_number, ibusEmployerRegistrationContacts.idoBase.employer_registration_contact_id }
                   ).FirstOrDefault();

                if (cdoEmployerRegistration != null && cdoEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                 
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010);// Entered Phone Number already used by another Employer Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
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
                //cdoEmployerRegistrationContacts cdoEmployerRegistration = dlBase.Select<cdoEmployerRegistrationContacts>(
                //    new string[] { "CONTACT_MAIL_ID", "EMPLOYER_REGISTRATION_CONTACT_ID" },
                //    new string[] { "=", "!=" },
                //    new object[] { ibusEmployerRegistrationContacts.idoBase.contact_mail_id, ibusEmployerRegistrationContacts.idoBase.employer_registration_contact_id }
                //    ).FirstOrDefault();

                string quert = @"select ec.* from APP_EMPLOYER_REGISTRATION_CONTACTS EC with(nolock)
                                join APP_EMPLOYER_REGISTRATION er with(nolock) on  ec.EMPLOYER_REGISTRATION_ID = er.EMPLOYER_REGISTRATION_ID
                                where ec.CONTACT_MAIL_ID = @CONTACT_MAIL_ID and ec.EMPLOYER_REGISTRATION_CONTACT_ID != @EMPLOYER_REGISTRATION_CONTACT_ID and
                                er.STATUS_VALUE not in ('REJEC')";

                busEmployerRegistrationContacts cdoEmployerRegistration = dlBase.Select<busEmployerRegistrationContacts>(
                    quert,
                   new string[] { "@CONTACT_MAIL_ID", "@EMPLOYER_REGISTRATION_CONTACT_ID" },
                   new object[] { ibusEmployerRegistrationContacts.idoBase.contact_mail_id, ibusEmployerRegistrationContacts.idoBase.employer_registration_contact_id }
                   ).FirstOrDefault();

                if (cdoEmployerRegistration != null && cdoEmployerRegistration.idoBase.employer_registration_id > 0)
                {
                    if (ibusEmployerRegistrationContacts.errorMsgList == null)
                        ibusEmployerRegistrationContacts.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2011);// Entered Email already used by another Employer Contact.
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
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
                if (ibusEmployerRegistrationContacts.errorMsgList == null)
                    ibusEmployerRegistrationContacts.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusEmployerRegistrationContacts.idoBase.contact_first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2012);//Contact First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistrationContacts.idoBase.contact_sur_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2013);//Contact SurName can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistrationContacts.idoBase.contact_mail_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2014);//Contact Mail Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistrationContacts.idoBase.contact_phone_number))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2015);//Contact Phone Number can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusEmployerRegistrationContacts.idoBase.contact_designation))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2016);//Contact Designation can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusEmployerRegistrationContacts.errorMsgList.Add(luMessage);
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
                ibusEmployerRegistrationContacts.ientAddress.ReferenceTypeId = MasterConstants.Address.ReferenceType.ReferenceType_id;
                ibusEmployerRegistrationContacts.ientAddress.ProvinceId = MasterConstants.Address.Province_Id;
                ibusEmployerRegistrationContacts.ientAddress.IslandId = MasterConstants.Address.Island_Id;
                ibusEmployerRegistrationContacts.ientAddress.CountryId = MasterConstants.Address.Country_Id;
                ibusEmployerRegistrationContacts.ientAddress.TikinaId = MasterConstants.Address.Tikina_Id;
                ibusEmployerRegistrationContacts.ientAddress.CityVillageId = MasterConstants.Address.City_or_Village_Id;

                return ibusEmployerRegistrationContacts.ientAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
