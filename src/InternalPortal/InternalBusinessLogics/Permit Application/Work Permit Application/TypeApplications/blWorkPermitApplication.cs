using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    public class blWorkPermitApplication : blPermitApplication
    {
        public blWorkPermitApplication(busPermitApplication abusPermitApplication) : base(abusPermitApplication) 
        {
            
        }

        #region CreateNewPermitinstance

        public blWorkPermitApplication GetWorkPermitbasedondType()
        {
            try
            {
                blWorkPermitApplication lblWorkPermitApplication = null;

                switch (ibusPermitApplication.idoBase.permit_type_value)
                {
                    case PermitApplicationConstants.PermitApplicationType.One_year_Less:
                        {
                            lblWorkPermitApplication = new blOneYearOrLessWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Three_Years:
                        {
                            lblWorkPermitApplication = new blThreeYearWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Non_Government:
                        {
                            lblWorkPermitApplication = new blNGOWorkPermitApplication(ibusPermitApplication);
                            break;  
                        }
                    case PermitApplicationConstants.PermitApplicationType.Maritine_Fishing:
                        {
                            lblWorkPermitApplication = new blFishingAndMaritimeWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                    case PermitApplicationConstants.PermitApplicationType.Secondments:
                        {
                            lblWorkPermitApplication = new blSecondmentWorkPermitApplication(ibusPermitApplication);
                            break;
                        }
                }
                return lblWorkPermitApplication;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion
    }
}
