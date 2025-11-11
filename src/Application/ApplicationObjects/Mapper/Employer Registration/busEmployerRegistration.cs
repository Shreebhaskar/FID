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
    public partial class busEmployerRegistration
    {
        public void GetBus(entEmployerRegistration aentEmployerRegistration)
        {
            Mapper.GetBus(aentEmployerRegistration, this.idoBase);

            if (aentEmployerRegistration.BlnShowReAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_re_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_re_assign_btn = false;
            }

            if (aentEmployerRegistration.BlnShowSelfAssignBtn == MasterConstants.YesConst)
            {
                this.idoBase.bln_show_self_assign_btn = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentEmployerRegistration.BlnIsAssignedOfficer == MasterConstants.YesConst)
            {
                this.idoBase.bln_is_assigned_officer = true;
            }
            else
            {
                this.idoBase.bln_show_self_assign_btn = false;
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationAssignedOfficerHistory != null && aentEmployerRegistration.PlstentEmployerRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (var lentEmployerRegistrationAssignedOfficerHistory in aentEmployerRegistration.PlstentEmployerRegistrationAssignedOfficerHistory)
                {
                    busEmployerRegistrationAssignedOfficerHistory lbusEmployerRegistrationAssignedOfficerHistory = new busEmployerRegistrationAssignedOfficerHistory();
                    lbusEmployerRegistrationAssignedOfficerHistory.GetBus(lentEmployerRegistrationAssignedOfficerHistory);
                    this.ilstbusEmployerRegistrationAssignedOfficerHistory.Add(lbusEmployerRegistrationAssignedOfficerHistory);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationDocument != null && aentEmployerRegistration.PlstentEmployerRegistrationDocument.Count > 0)
            {
                foreach (var lentEmployerRegistrationDocument in aentEmployerRegistration.PlstentEmployerRegistrationDocument)
                {
                    busEmployerRegistrationDocument lbusEmployerRegistrationDocument = new busEmployerRegistrationDocument();
                    lbusEmployerRegistrationDocument.GetBus(lentEmployerRegistrationDocument);
                    this.ilstbusEmployerRegistrationDocument.Add(lbusEmployerRegistrationDocument);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationNotes != null && aentEmployerRegistration.PlstentEmployerRegistrationNotes.Count > 0)
            {
                foreach (var lentEmployerRegistrationNotes in aentEmployerRegistration.PlstentEmployerRegistrationNotes)
                {
                    busEmployerRegistrationNotes lbusEmployerRegistrationNotes = new busEmployerRegistrationNotes();
                    lbusEmployerRegistrationNotes.GetBus(lentEmployerRegistrationNotes);
                    this.ilstbusEmployerRegistrationNotes.Add(lbusEmployerRegistrationNotes);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationStatusHistory != null && aentEmployerRegistration.PlstentEmployerRegistrationStatusHistory.Count > 0)
            {
                foreach (var lentEmployerRegistrationStatusHistory in aentEmployerRegistration.PlstentEmployerRegistrationStatusHistory)
                {
                    busEmployerRegistrationStatusHistory lbusEmployerRegistrationStatusHistory = new busEmployerRegistrationStatusHistory();
                    lbusEmployerRegistrationStatusHistory.GetBus(lentEmployerRegistrationStatusHistory);
                    this.ilstbusEmployerRegistrationStatusHistory.Add(lbusEmployerRegistrationStatusHistory);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationEmailHistory != null && aentEmployerRegistration.PlstentEmployerRegistrationEmailHistory.Count > 0)
            {
                foreach (var lentEmployerRegistrationEmailHistory in aentEmployerRegistration.PlstentEmployerRegistrationEmailHistory)
                {
                    busEmployerRegistrationEmailHistory lbusEmployerRegistrationEmailHistory = new busEmployerRegistrationEmailHistory();
                    lbusEmployerRegistrationEmailHistory.GetBus(lentEmployerRegistrationEmailHistory);
                    this.ilstbusEmployerRegistrationEmailHistory.Add(lbusEmployerRegistrationEmailHistory);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationChecklist != null && aentEmployerRegistration.PlstentEmployerRegistrationChecklist.Count > 0)
            {
                foreach (var lentEmployerRegistrationChecklist in aentEmployerRegistration.PlstentEmployerRegistrationChecklist)
                {
                    busEmployerRegistrationChecklist lbusEmployerRegistrationChecklist = new busEmployerRegistrationChecklist();
                    lbusEmployerRegistrationChecklist.GetBus(lentEmployerRegistrationChecklist);
                    this.ilstbusEmployerRegistrationChecklist.Add(lbusEmployerRegistrationChecklist);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationSearch != null && aentEmployerRegistration.PlstentEmployerRegistrationSearch.Count > 0)
            {
                foreach (var lentEmployerRegistrationSearch in aentEmployerRegistration.PlstentEmployerRegistrationSearch)
                {
                    busEmployerRegistrationSearch lbusEmployerRegistrationSearch = new busEmployerRegistrationSearch();
                    lbusEmployerRegistrationSearch.GetBus(lentEmployerRegistrationSearch);
                    this.ilstbusEmployerRegistrationSearch.Add(lbusEmployerRegistrationSearch);
                }
            }

            if (aentEmployerRegistration.PlstentEmployerRegistrationContacts != null && aentEmployerRegistration.PlstentEmployerRegistrationContacts.Count > 0)
            {
                foreach (var lentEmployerRegistrationContacts in aentEmployerRegistration.PlstentEmployerRegistrationContacts)
                {
                    busEmployerRegistrationContacts lbusEmployerRegistrationContacts = new busEmployerRegistrationContacts();
                    lbusEmployerRegistrationContacts.GetBus(lentEmployerRegistrationContacts);
                    this.ilstbusEmployerRegistrationContacts.Add(lbusEmployerRegistrationContacts);
                }
            }

            if(aentEmployerRegistration.IentEmployerRegistrationPrimaryContacts != null)
            {
                this.ibusEmployerRegistrationPrimaryContact = new busEmployerRegistrationContacts();
               this.ibusEmployerRegistrationPrimaryContact.GetBus(aentEmployerRegistration.IentEmployerRegistrationPrimaryContacts);
            }

            if(aentEmployerRegistration.IentAddress != null)
            {
                this.ientAddress = new Master.Entity.entAddress();
                this.ientAddress = aentEmployerRegistration.IentAddress;
            }

        }

        public entEmployerRegistration GetProto()
        {
            entEmployerRegistration lentEmployerRegistration = new entEmployerRegistration();
            Mapper.GetProto(this.idoBase, lentEmployerRegistration);

            if(this.idoBase.bln_show_re_assign_btn==true)
            {
                lentEmployerRegistration.BlnShowReAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentEmployerRegistration.BlnShowReAssignBtn = MasterConstants.NoConst;
            }

            if (this.idoBase.bln_show_self_assign_btn == true)
            {
                lentEmployerRegistration.BlnShowSelfAssignBtn = MasterConstants.YesConst;
            }
            else
            {
                lentEmployerRegistration.BlnShowSelfAssignBtn = MasterConstants.NoConst;
            }
            if (this.idoBase.bln_is_assigned_officer == true)
            {
                lentEmployerRegistration.BlnIsAssignedOfficer = MasterConstants.YesConst;
            }
            else
            {
                lentEmployerRegistration.BlnIsAssignedOfficer = MasterConstants.NoConst;
            }


            if (this.ilstbusEmployerRegistrationAssignedOfficerHistory != null && this.ilstbusEmployerRegistrationAssignedOfficerHistory.Count > 0)
            {
                foreach (busEmployerRegistrationAssignedOfficerHistory obj in this.ilstbusEmployerRegistrationAssignedOfficerHistory)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationAssignedOfficerHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationContacts != null && this.ilstbusEmployerRegistrationContacts.Count > 0)
            {
                foreach (busEmployerRegistrationContacts obj in this.ilstbusEmployerRegistrationContacts)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationContacts.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationDocument != null && this.ilstbusEmployerRegistrationDocument.Count > 0)
            {
                foreach (busEmployerRegistrationDocument obj in this.ilstbusEmployerRegistrationDocument)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationDocument.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationNotes != null && this.ilstbusEmployerRegistrationNotes.Count > 0)
            {
                foreach (busEmployerRegistrationNotes obj in this.ilstbusEmployerRegistrationNotes)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationNotes.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationStatusHistory != null && this.ilstbusEmployerRegistrationStatusHistory.Count > 0)
            {
                foreach (busEmployerRegistrationStatusHistory obj in this.ilstbusEmployerRegistrationStatusHistory)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationStatusHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationEmailHistory != null && this.ilstbusEmployerRegistrationEmailHistory.Count > 0)
            {
                foreach (busEmployerRegistrationEmailHistory obj in this.ilstbusEmployerRegistrationEmailHistory)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationEmailHistory.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationChecklist != null && this.ilstbusEmployerRegistrationChecklist.Count > 0)
            {
                foreach (busEmployerRegistrationChecklist obj in this.ilstbusEmployerRegistrationChecklist)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationChecklist.Add(obj.GetProto());
                }
            }

            if (this.ilstbusEmployerRegistrationSearch != null && this.ilstbusEmployerRegistrationSearch.Count > 0)
            {
                foreach (busEmployerRegistrationSearch obj in this.ilstbusEmployerRegistrationSearch)
                {
                    lentEmployerRegistration.PlstentEmployerRegistrationSearch.Add(obj.GetProto());
                }
            }

            if (this.ibusEmployerRegistrationPrimaryContact != null)
            {
                lentEmployerRegistration.IentEmployerRegistrationPrimaryContacts = new entEmployerRegistrationContacts();
                lentEmployerRegistration.IentEmployerRegistrationPrimaryContacts = this.ibusEmployerRegistrationPrimaryContact.GetProto();
            }

            if(this.ientAddress != null)
            {
                lentEmployerRegistration.IentAddress = new Master.Entity.entAddress();   
                lentEmployerRegistration.IentAddress = this.ientAddress;   
            }

            CommonMapper.SetMessages(this, lentEmployerRegistration);
            return lentEmployerRegistration;
        }
    }


    public partial class busEmployerRegistrationSearchScreen
    {
        public void GetBus(entEmployerRegistrationSearchscreen aentEmployerRegistrationSearchscreen)
        {
            Mapper.GetBus(aentEmployerRegistrationSearchscreen, this);

            SetSortByColumn(this);

            this.isortorder = aentEmployerRegistrationSearchscreen.Isortorder;
            this.Ascending = aentEmployerRegistrationSearchscreen.Isortorder;
            this.isortcolumn = aentEmployerRegistrationSearchscreen.Isortcolumn;
        }
        private void SetSortByColumn(busEmployerRegistrationSearchScreen abusEmployerRegistrationSearchScreen)
        {
            try
            {
                if (!string.IsNullOrEmpty(abusEmployerRegistrationSearchScreen.isortcolumn) && !string.IsNullOrWhiteSpace(abusEmployerRegistrationSearchScreen.isortcolumn))
                {
                    switch (abusEmployerRegistrationSearchScreen.isortcolumn)
                    {
                        case EmployerRegistrationConstants.EmployerRegistrationsearch.REGISTRATION_REF_NO:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.REGISTRATION_REF_NO";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.ORGANIZATION_NAME:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.ORGANIZATION_NAME";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.ORGANIZATION_TYPE_VALUE:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.ORGANIZATION_TYPE_VALUE";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.INDUSTRY_TYPE_VALUE:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.INDUSTRY_TYPE_VALUE";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.EMAIL_ID:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.EMAIL_ID";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.CONTACT_NUMBER:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.CONTACT_NUMBER";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.STATUS_VALUE:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.STATUS_VALUE";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.APPROVED_DATE:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.APPROVED_DATE";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.CONTACT_FIRST_NAME:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ERC.CONTACT_FIRST_NAME";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.CONTACT_SUR_NAME:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ERC.CONTACT_SUR_NAME";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        case EmployerRegistrationConstants.EmployerRegistrationsearch.CONTACT_MAIL_ID:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ERC.CONTACT_MAIL_ID";
                            abusEmployerRegistrationSearchScreen.Ascending = abusEmployerRegistrationSearchScreen.isortorder;
                            break;

                        default:
                            abusEmployerRegistrationSearchScreen.OrderByColumnName = "ER.EMPLOYER_REGISTRATION_ID";
                            abusEmployerRegistrationSearchScreen.Ascending = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entEmployerRegistrationSearchscreen GetProto()
        {
            entEmployerRegistrationSearchscreen lentEmployerRegistrationSearchscreen = new entEmployerRegistrationSearchscreen();
            Mapper.GetProto(this, lentEmployerRegistrationSearchscreen);
            return lentEmployerRegistrationSearchscreen;
        }
    }

    public partial class busEmployerRegistrationSearchScreenSet
    {
        public entEmployerRegistrationSearchResultset GetProto()
        {
            entEmployerRegistrationSearchResultset lentEmployerRegistrationSearchResultset = new entEmployerRegistrationSearchResultset();
            Mapper.GetProto(this, lentEmployerRegistrationSearchResultset);
            return lentEmployerRegistrationSearchResultset;
        }
    }
}
