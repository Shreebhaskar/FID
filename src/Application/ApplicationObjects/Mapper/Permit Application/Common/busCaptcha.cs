using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busCaptcha
    {
        public entCaptcha GetProto()
        {
            entCaptcha lentCaptcha = new entCaptcha();
            Mapper.GetProto(this, lentCaptcha);
            return lentCaptcha;
        }
    }
}
