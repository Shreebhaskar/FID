using Galaxy.BaseObjects;
using System;
using System.Runtime.Serialization;
using ITGCommonServiceContract;

namespace Master.BusinessObject
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busAddress : busBase
    {
        public busAddress()
        {
            idoBase = new cdoAddress();
        }

        [DataMember]
        public cdoAddress idoBase { get; set; }

        [DataMember]
        public List<entDDLClass> ientDDLMuncipality { get; set; }

        [DataMember]
        public List<entDDLClass> ientDDLLocation { get; set; }

        [DataMember]
        public List<entDDLClass> ientDDLIsland { get; set; }

        [DataMember]
        public List<entDDLClass> ientDDLProvince { get; set; }

        [DataMember]
        public List<entDDLClass> ientDDLCountry { get; set; }


    }
}
