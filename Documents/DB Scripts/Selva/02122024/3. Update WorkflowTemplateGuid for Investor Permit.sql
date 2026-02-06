
update itg_config_meta_data set META_DATA_VALUE = '903823b9-e7c5-49bb-a6a5-c8169d6ccc0c' where CONFIG_VALUE_SERIAL_ID = (select CONFIG_VALUE_SERIAL_ID from itg_config_value with(nolock) where CONFIG_ID = 1000
and CONFIG_CONSTANT = 'INPER') and META_DATA_NAME = 'WorkflowTemplateGuid'