Alter table APP_EMPLOYER_CONTACTS
add EFFECTIVE_DATE datetime;

Alter table APP_AGENT_CONTACT
add EFFECTIVE_DATE datetime;

Alter table APP_EMPLOYER
add REGISTRATION_DATE datetime;

Alter table APP_AGENT
add REGISTRATION_DATE datetime;

Alter table APP_AGENT_REGISTRATION
add REGISTRATION_DATE datetime;

Alter table APP_EMPLOYER_REGISTRATION
add REGISTRATION_DATE datetime;

Alter table APP_EMPLOYER_AGENT_LINK
add START_DATE datetime not null;

Alter table APP_EMPLOYER_AGENT_LINK
add END_DATE datetime null;
