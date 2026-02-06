Delete
FROM itg_config_meta_data
WHERE config_value_serial_id = (
    SELECT TOP 1 config_value_serial_id 
    FROM itg_config_value 
    WHERE config_id = 1007
    AND config_constant = 'OTHER'
    AND config_const_description = 'Other'
) 
AND META_DATA_NAME = 'IBMSPermitIntegration'
AND META_DATA_VALUE = 'O';


Delete FROM itg_config_value
WHERE config_id = 1007
AND config_constant = 'OTHER'
AND config_const_description = 'Other';
