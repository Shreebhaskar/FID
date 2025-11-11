using ApplicationConstants;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blOneYearOrLessWorkPermitApplication : blWorkPermitApplication
    {
        public blOneYearOrLessWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication)
        {
          
        }

        
    }
}
