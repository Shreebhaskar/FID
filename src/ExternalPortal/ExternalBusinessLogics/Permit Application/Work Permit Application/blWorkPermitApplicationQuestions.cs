using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics.Permit_Application.Work_Permit_Application
{
   
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationQuestions : blBase
    {
        public blWorkPermitApplicationQuestions(busWorkPermitApplicationQuestions abusWorkPermitApplicationQuestions) : base(abusWorkPermitApplicationQuestions)
        {
            ibusWorkPermitApplicationQuestions = abusWorkPermitApplicationQuestions;
            iDLBase = new dlBase(abusWorkPermitApplicationQuestions.idoBase);
        }
        [DataMember]
        public busWorkPermitApplicationQuestions ibusWorkPermitApplicationQuestions { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveApplicationQuestions()
        {
            try
            {
                Save();
            }
            catch(Exception ex)
            {

            }
        }
    }
}
