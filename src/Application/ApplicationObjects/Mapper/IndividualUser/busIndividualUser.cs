using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busIndividualUser
    {
        public void GetBus(entIndividualUser aentIndividualUser)
        {
            Mapper.GetBus(aentIndividualUser, this.idoBase);

            this.ientPhotoFile = new entPhotoFile();
            if (aentIndividualUser.PentPhotoFile != null)
            {
                this.ientPhotoFile = aentIndividualUser.PentPhotoFile;
            }
        }

        public entIndividualUser GetProto()
        {
            entIndividualUser lentIndividualUser = new entIndividualUser();
            Mapper.GetProto(this.idoBase, lentIndividualUser);

            if (this.ientPhotoFile != null)
            {
                lentIndividualUser.PentPhotoFile = this.ientPhotoFile;
            }
            else
            {
                lentIndividualUser.PentPhotoFile = new entPhotoFile();
            }

            CommonMapper.SetMessages(this, lentIndividualUser);
            return lentIndividualUser;
        }
    }

    public partial class busIndividualUserSearch
    {
        public void GetBus(entIndividualUserSearch aentIndividualUserSearch)
        {
            Mapper.GetBus(aentIndividualUserSearch, this);

            SetSortByColumn(this);

            this.isortorder = aentIndividualUserSearch.Isortorder;
            this.Ascending = aentIndividualUserSearch.Isortorder;
            this.isortcolumn = aentIndividualUserSearch.Isortcolumn;
        }

        private void SetSortByColumn(busIndividualUserSearch abusIndividualUserSearch)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusIndividualUserSearch.isortcolumn) && !string.IsNullOrWhiteSpace(abusIndividualUserSearch.isortcolumn))
                {
                    switch (abusIndividualUserSearch.isortcolumn)
                    {
                        case "individualUserName":
                            abusIndividualUserSearch.OrderByColumnName = "IU.FIRST_NAME";
                            abusIndividualUserSearch.Ascending = abusIndividualUserSearch.isortorder;
                            break;

                        case "dateOfBirth":
                            abusIndividualUserSearch.OrderByColumnName = "IU.DATE_OF_BIRTH";
                            abusIndividualUserSearch.Ascending = abusIndividualUserSearch.isortorder;
                            break;

                        case "nationalityDescription":
                            abusIndividualUserSearch.OrderByColumnName = "IU.NATIONALITY_VALUE";
                            abusIndividualUserSearch.Ascending = abusIndividualUserSearch.isortorder;
                            break;

                        case "genderDescription":
                            abusIndividualUserSearch.OrderByColumnName = "IU.GENDER_VALUE";
                            abusIndividualUserSearch.Ascending = abusIndividualUserSearch.isortorder;
                            break;

                        case "emailId":
                            abusIndividualUserSearch.OrderByColumnName = "IU.VERIFIED_EMAIL_ID";
                            abusIndividualUserSearch.Ascending = abusIndividualUserSearch.isortorder;
                            break;

                        case "contactNumber":
                            abusIndividualUserSearch.OrderByColumnName = "IU.NEW_MOBILE_NO";
                            abusIndividualUserSearch.Ascending = abusIndividualUserSearch.isortorder;
                            break;

                        default:
                            abusIndividualUserSearch.OrderByColumnName = "IU.INDIVIDUAL_USER_ID";
                            abusIndividualUserSearch.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entIndividualUserSearch GetProto()
        {
            entIndividualUserSearch lentIndividualUserSearch = new entIndividualUserSearch();
            Mapper.GetProto(this, lentIndividualUserSearch);
            return lentIndividualUserSearch;
        }
    }

    public partial class busIndividualUserSearchSet
    {
        public entIndividualUserSearchResultset GetProto()
        {
            entIndividualUserSearchResultset lentIndividualUserSearchResultset = new entIndividualUserSearchResultset();
            Mapper.GetProto(this, lentIndividualUserSearchResultset);
            return lentIndividualUserSearchResultset;
        }
    }
}
