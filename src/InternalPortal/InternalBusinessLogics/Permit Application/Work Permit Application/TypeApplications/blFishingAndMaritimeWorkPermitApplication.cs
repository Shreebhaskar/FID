using ApplicationObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blFishingAndMaritimeWorkPermitApplication : blWorkPermitApplication
    {
        public blFishingAndMaritimeWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {

        }
    }
}
