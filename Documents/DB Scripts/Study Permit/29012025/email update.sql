
Update itg_config_meta_data
set META_DATA_VALUE='EmailTemplates\StudyPermitLetterForApproval.xml'
where META_DATA_NAME='filename' and CONFIG_VALUE_SERIAL_ID = (Select CONFIG_VALUE_SERIAL_ID from itg_config_value where CONFIG_ID=9 and CONFIG_CONSTANT='STYPR')
Update itg_config_meta_data
set META_DATA_VALUE='EmailTemplates\StudyPermitRejectionLetter.xml'
where META_DATA_NAME='filename' and CONFIG_VALUE_SERIAL_ID = (Select CONFIG_VALUE_SERIAL_ID from itg_config_value where CONFIG_ID=9 and CONFIG_CONSTANT='STRRJ')
Update itg_config_meta_data
set META_DATA_VALUE='EmailTemplates\ResidentPermitLetterForApproval.xml'
where META_DATA_NAME='filename' and CONFIG_VALUE_SERIAL_ID = (Select CONFIG_VALUE_SERIAL_ID from itg_config_value where CONFIG_ID=9 and CONFIG_CONSTANT='REYPR')
Update itg_config_meta_data
set META_DATA_VALUE='EmailTemplates\ResidentPermitRejectionLetter.xml'
where META_DATA_NAME='filename' and CONFIG_VALUE_SERIAL_ID = (Select CONFIG_VALUE_SERIAL_ID from itg_config_value where CONFIG_ID=9 and CONFIG_CONSTANT='RSRRJ')
