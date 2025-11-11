using ApplicationConstants;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInstitutionRegistration
    {
        public void GetBus(entInstitutionRegistration aentInstitutionRegistration)
        {
            Mapper.GetBus(aentInstitutionRegistration, this.idoBase);

            if (aentInstitutionRegistration.BlnShowReAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_re_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_re_assign_btn = false;
            }

            if (aentInstitutionRegistration.BlnShowSelfAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_self_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentInstitutionRegistration.BlnIsAssignedOfficer == MasterConstants.YesConst)
            {
                this.idoBase.bln_is_assigned_officer = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationAssignedOfficerHistory != null && aentInstitutionRegistration.PlstentInstitutionRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (var lentInstitutionRegistrationAssignedOfficerHistory in aentInstitutionRegistration.PlstentInstitutionRegistrationAssignedOfficerHistory)
                {
                    busInstitutionRegistrationAssignedOfficerHistory lbusInstitutionRegistrationAssignedOfficerHistory = new busInstitutionRegistrationAssignedOfficerHistory();
                    lbusInstitutionRegistrationAssignedOfficerHistory.GetBus(lentInstitutionRegistrationAssignedOfficerHistory);
                    this.ilstbusInstitutionRegistrationAssignedOfficerHistory.Add(lbusInstitutionRegistrationAssignedOfficerHistory);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationDocument != null && aentInstitutionRegistration.PlstentInstitutionRegistrationDocument.Count > 0)
            {
                foreach (var lentInstitutionRegistrationDocument in aentInstitutionRegistration.PlstentInstitutionRegistrationDocument)
                {
                    busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = new busInstitutionRegistrationDocument();
                    lbusInstitutionRegistrationDocument.GetBus(lentInstitutionRegistrationDocument);
                    this.ilstbusInstitutionRegistrationDocument.Add(lbusInstitutionRegistrationDocument);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationNotes != null && aentInstitutionRegistration.PlstentInstitutionRegistrationNotes.Count > 0)
            {
                foreach (var lentInstitutionRegistrationNotes in aentInstitutionRegistration.PlstentInstitutionRegistrationNotes)
                {
                    busInstitutionRegistrationNotes lbusInstitutionRegistrationNotes = new busInstitutionRegistrationNotes();
                    lbusInstitutionRegistrationNotes.GetBus(lentInstitutionRegistrationNotes);
                    this.ilstbusInstitutionRegistrationNotes.Add(lbusInstitutionRegistrationNotes);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationStatusHistory != null && aentInstitutionRegistration.PlstentInstitutionRegistrationStatusHistory.Count > 0)
            {
                foreach (var lentInstitutionRegistrationStatusHistory in aentInstitutionRegistration.PlstentInstitutionRegistrationStatusHistory)
                {
                    busInstitutionRegistrationStatusHistory lbusInstitutionRegistrationStatusHistory = new busInstitutionRegistrationStatusHistory();
                    lbusInstitutionRegistrationStatusHistory.GetBus(lentInstitutionRegistrationStatusHistory);
                    this.ilstbusInstitutionRegistrationStatusHistory.Add(lbusInstitutionRegistrationStatusHistory);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationEmailHistory != null && aentInstitutionRegistration.PlstentInstitutionRegistrationEmailHistory.Count > 0)
            {
                foreach (var lentInstitutionRegistrationEmailHistory in aentInstitutionRegistration.PlstentInstitutionRegistrationEmailHistory)
                {
                    busInstitutionRegistrationEmailHistory lbusInstitutionRegistrationEmailHistory = new busInstitutionRegistrationEmailHistory();
                    lbusInstitutionRegistrationEmailHistory.GetBus(lentInstitutionRegistrationEmailHistory);
                    this.ilstbusInstitutionRegistrationEmailHistory.Add(lbusInstitutionRegistrationEmailHistory);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationChecklist != null && aentInstitutionRegistration.PlstentInstitutionRegistrationChecklist.Count > 0)
            {
                foreach (var lentInstitutionRegistrationChecklist in aentInstitutionRegistration.PlstentInstitutionRegistrationChecklist)
                {
                    busInstitutionRegistrationChecklist lbusInstitutionRegistrationChecklist = new busInstitutionRegistrationChecklist();
                    lbusInstitutionRegistrationChecklist.GetBus(lentInstitutionRegistrationChecklist);
                    this.ilstbusInstitutionRegistrationChecklist.Add(lbusInstitutionRegistrationChecklist);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationSearch != null && aentInstitutionRegistration.PlstentInstitutionRegistrationSearch.Count > 0)
            {
                foreach (var lentInstitutionRegistrationSearch in aentInstitutionRegistration.PlstentInstitutionRegistrationSearch)
                {
                    busInstitutionRegistrationSearch lbusInstitutionRegistrationSearch = new busInstitutionRegistrationSearch();
                    lbusInstitutionRegistrationSearch.GetBus(lentInstitutionRegistrationSearch);
                    this.ilstbusInstitutionRegistrationSearch.Add(lbusInstitutionRegistrationSearch);
                }
            }

            if (aentInstitutionRegistration.PlstentInstitutionRegistrationContacts != null && aentInstitutionRegistration.PlstentInstitutionRegistrationContacts.Count > 0)
            {
                foreach (var lentInstitutionRegistrationContacts in aentInstitutionRegistration.PlstentInstitutionRegistrationContacts)
                {
                    busInstitutionRegistrationContacts lbusInstitutionRegistrationContacts = new busInstitutionRegistrationContacts();
                    lbusInstitutionRegistrationContacts.GetBus(lentInstitutionRegistrationContacts);
                    this.ilstbusInstitutionRegistrationContacts.Add(lbusInstitutionRegistrationContacts);
                }
            }

            if(aentInstitutionRegistration.IentInstitutionRegistrationPrimaryContacts != null)
            {
                this.ibusInstitutionRegistrationPrimaryContact = new busInstitutionRegistrationContacts();
               this.ibusInstitutionRegistrationPrimaryContact.GetBus(aentInstitutionRegistration.IentInstitutionRegistrationPrimaryContacts);
            }

            if(aentInstitutionRegistration.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentInstitutionRegistration.IentAddress;
            }

        }

        public entInstitutionRegistration GetProto()
        {
            entInstitutionRegistration lentInstitutionRegistration = new entInstitutionRegistration();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistration);

            if(this.idoBase.bln_show_re_assign_btn==true)
            {
                lentInstitutionRegistration.BlnShowReAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentInstitutionRegistration.BlnShowReAssignBtn = MasterConstants.NoConst;
            }

            if (this.idoBase.bln_show_self_assign_btn == true)
            {
                lentInstitutionRegistration.BlnShowSelfAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentInstitutionRegistration.BlnShowSelfAssignBtn = MasterConstants.NoConst;
            }
            if (this.idoBase.bln_is_assigned_officer == true)
            {
                lentInstitutionRegistration.BlnIsAssignedOfficer = MasterConstants.YesConst;
            }
            else
            {
                lentInstitutionRegistration.BlnIsAssignedOfficer = MasterConstants.NoConst;
            }


            if (this.ilstbusInstitutionRegistrationAssignedOfficerHistory != null && this.ilstbusInstitutionRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (busInstitutionRegistrationAssignedOfficerHistory obj in this.ilstbusInstitutionRegistrationAssignedOfficerHistory)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationAssignedOfficerHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationContacts != null && this.ilstbusInstitutionRegistrationContacts.Count > 0)
            {
                foreach (busInstitutionRegistrationContacts obj in this.ilstbusInstitutionRegistrationContacts)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationContacts.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationDocument != null && this.ilstbusInstitutionRegistrationDocument.Count > 0)
            {
                foreach (busInstitutionRegistrationDocument obj in this.ilstbusInstitutionRegistrationDocument)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationDocument.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationNotes != null && this.ilstbusInstitutionRegistrationNotes.Count > 0)
            {
                foreach (busInstitutionRegistrationNotes obj in this.ilstbusInstitutionRegistrationNotes)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationNotes.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationStatusHistory != null && this.ilstbusInstitutionRegistrationStatusHistory.Count > 0)
            {
                foreach (busInstitutionRegistrationStatusHistory obj in this.ilstbusInstitutionRegistrationStatusHistory)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationStatusHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationEmailHistory != null && this.ilstbusInstitutionRegistrationEmailHistory.Count > 0)
            {
                foreach (busInstitutionRegistrationEmailHistory obj in this.ilstbusInstitutionRegistrationEmailHistory)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationEmailHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationChecklist != null && this.ilstbusInstitutionRegistrationChecklist.Count > 0)
            {
                foreach (busInstitutionRegistrationChecklist obj in this.ilstbusInstitutionRegistrationChecklist)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationChecklist.Add(obj.GetProto());
                }
            }

            if (this.ilstbusInstitutionRegistrationSearch != null && this.ilstbusInstitutionRegistrationSearch.Count > 0)
            {
                foreach (busInstitutionRegistrationSearch obj in this.ilstbusInstitutionRegistrationSearch)
                {
                    lentInstitutionRegistration.PlstentInstitutionRegistrationSearch.Add(obj.GetProto());
                }
            }

            if (this.ibusInstitutionRegistrationPrimaryContact != null)
            {
                lentInstitutionRegistration.IentInstitutionRegistrationPrimaryContacts = new entInstitutionRegistrationContacts();
                lentInstitutionRegistration.IentInstitutionRegistrationPrimaryContacts = this.ibusInstitutionRegistrationPrimaryContact.GetProto();
            }

            if(this.ientAddress != null)
            {
                lentInstitutionRegistration.IentAddress = new Master.Entity.entAddress();   
                lentInstitutionRegistration.IentAddress = this.ientAddress;   
            }

            CommonMapper.SetMessages(this, lentInstitutionRegistration);
            return lentInstitutionRegistration;
        }
    }


    public partial class busInstitutionRegistrationSearchScreen
    {
        public void GetBus(entInstitutionRegistrationSearchscreen aentInstitutionRegistrationSearchscreen)
        {
            Mapper.GetBus(aentInstitutionRegistrationSearchscreen, this);

            SetSortByColumn(this);

            this.isortorder = aentInstitutionRegistrationSearchscreen.Isortorder;
            this.Ascending = aentInstitutionRegistrationSearchscreen.Isortorder;
            this.isortcolumn = aentInstitutionRegistrationSearchscreen.Isortcolumn;
        }
        private void SetSortByColumn(busInstitutionRegistrationSearchScreen abusInstitutionRegistrationSearchScreen)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusInstitutionRegistrationSearchScreen.isortcolumn) && !string.IsNullOrWhiteSpace(abusInstitutionRegistrationSearchScreen.isortcolumn))
                {
                    switch (abusInstitutionRegistrationSearchScreen.isortcolumn)
                    {
                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.REGISTRATION_REF_NO:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.REGISTRATION_REF_NO";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.ORGANIZATION_NAME:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.ORGANIZATION_NAME";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.ORGANIZATION_TYPE_VALUE:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.ORGANIZATION_TYPE_VALUE";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.INDUSTRY_TYPE_VALUE:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.INDUSTRY_TYPE_VALUE";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.EMAIL_ID:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.EMAIL_ID";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.CONTACT_NUMBER:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.CONTACT_NUMBER";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.STATUS_VALUE:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.STATUS_VALUE";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.APPROVED_DATE:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.APPROVED_DATE";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.CONTACT_FIRST_NAME:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IRC.CONTACT_FIRST_NAME";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.CONTACT_SUR_NAME:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IRC.CONTACT_SUR_NAME";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        case InstitutionRegistrationConstants.InstitutionRegistrationsearch.CONTACT_MAIL_ID:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IRC.CONTACT_MAIL_ID";
                            abusInstitutionRegistrationSearchScreen.Ascending = abusInstitutionRegistrationSearchScreen.isortorder;
                            break;

                        default:
                            abusInstitutionRegistrationSearchScreen.OrderByColumnName = "IR.EMPLOYER_REGISTRATION_ID";
                            abusInstitutionRegistrationSearchScreen.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entInstitutionRegistrationSearchscreen GetProto()
        {
            entInstitutionRegistrationSearchscreen lentInstitutionRegistrationSearchscreen = new entInstitutionRegistrationSearchscreen();
            Mapper.GetProto(this, lentInstitutionRegistrationSearchscreen);
            return lentInstitutionRegistrationSearchscreen;
        }
    }

    public partial class busInstitutionRegistrationSearchScreenSet
    {
        public entInstitutionRegistrationSearchResultset GetProto()
        {
            entInstitutionRegistrationSearchResultset lentInstitutionRegistrationSearchResultset = new entInstitutionRegistrationSearchResultset();
            Mapper.GetProto(this, lentInstitutionRegistrationSearchResultset);
            return lentInstitutionRegistrationSearchResultset;
        }
    }
}
