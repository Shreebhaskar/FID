using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blIndividualRegistration : blBase
    {
        public blIndividualRegistration(busIndividualRegistration abusIndividualRegistration) : base(abusIndividualRegistration)
        {
            ibusIndividualRegistration = abusIndividualRegistration;
            iDLBase = new dlBase(abusIndividualRegistration.idoBase);
        }

        [DataMember]
        public busIndividualRegistration ibusIndividualRegistration { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CheckIfUserEmailAlreadyExists()
        {

            try
            {
                cdoIndividualRegistration lcdoIndividualRegistration = dlBase.Select<cdoIndividualRegistration>(
                    new string[] { "EMAIL_ID", "INDIVIDUAL_REGISTRATION_ID" },
                    new string[] { "=", "!=" },
                    new object[] { ibusIndividualRegistration.idoBase.email_id, ibusIndividualRegistration.idoBase.individual_registration_id }
                    ).FirstOrDefault();

                if (lcdoIndividualRegistration != null && lcdoIndividualRegistration.individual_registration_id > 0)
                {
                    if (ibusIndividualRegistration.errorMsgList == null)
                        ibusIndividualRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);// Entered Email already used by another User.
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfUserContactNumberAlreadyExists()
        {

            try
            {
                cdoIndividualRegistration lcdoIndividualRegistration = dlBase.Select<cdoIndividualRegistration>(
                    new string[] { "MOBILE_NO", "INDIVIDUAL_REGISTRATION_ID" },
                    new string[] { "=", "!=" },
                    new object[] { ibusIndividualRegistration.idoBase.mobile_no, ibusIndividualRegistration.idoBase.individual_registration_id }
                    ).FirstOrDefault();

                if (lcdoIndividualRegistration != null && lcdoIndividualRegistration.individual_registration_id > 0)
                {
                    if (ibusIndividualRegistration.errorMsgList == null)
                        ibusIndividualRegistration.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);// Entered Conatct Number already used by another User.
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ValidateMandatoryFields() 
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ibusIndividualRegistration.idoBase.first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualRegistration.idoBase.last_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//Last Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }

                if (ibusIndividualRegistration.idoBase.date_of_birth == null)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//Date of birh can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualRegistration.idoBase.nationality_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//Natinality can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualRegistration.idoBase.email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//Email Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualRegistration.idoBase.mobile_no))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//Mobile No can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualRegistration.idoBase.gender_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1111);//Gender can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualRegistration.errorMsgList.Add(luMessage);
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
