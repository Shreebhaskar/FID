using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoQualifiedEmployer : doQualifiedEmployer
    {
        public cdoQualifiedEmployer() 
        {
            status_id = 2007;
        }
        [DataMember]
        [ITGConfigValueDescription]
        public string  status_description { get; set; }


    }
}
