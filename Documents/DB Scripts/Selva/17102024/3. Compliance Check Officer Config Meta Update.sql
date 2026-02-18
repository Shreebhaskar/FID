update itg_config_meta_data set META_DATA_VALUE = 'Compliance Check Officer' 
where CONFIG_VALUE_SERIAL_ID = (select CONFIG_VALUE_SERIAL_ID from itg_config_value with(nolock) where CONFIG_ID = 4008 and CONFIG_CONSTANT = 'REFCC')
and META_DATA_NAME = 'statusflow'