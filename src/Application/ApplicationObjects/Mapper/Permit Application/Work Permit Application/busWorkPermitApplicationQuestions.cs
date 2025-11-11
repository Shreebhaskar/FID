using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Master.Entity;
using Galaxy.Common;

namespace ApplicationObjects
{

    public partial class busWorkPermitApplicationQuestions
    {
        public void GetBus(entWorkPermitApplicationQuestions aentWorkPermitApplicationQuestions)
        {
            Mapper.GetBus(aentWorkPermitApplicationQuestions, this.idoBase);
        }
        public entWorkPermitApplicationQuestions GetProto()
        {
            entWorkPermitApplicationQuestions lentWorkPermitApplicationQuestions = new entWorkPermitApplicationQuestions();
            Mapper.GetProto(this.idoBase, lentWorkPermitApplicationQuestions);
            CommonMapper.SetMessages(this, lentWorkPermitApplicationQuestions);
            return lentWorkPermitApplicationQuestions;
        }
    }
}
