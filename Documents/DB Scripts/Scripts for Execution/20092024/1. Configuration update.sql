update itg_config_value set CONFIG_CONST_DESCRIPTION = 'Work Permit Category: Long Term(3 Years)' where  CONFIG_CONSTANT = 'WP3YA'

--select * from itg_config_value with(nolock) where CONFIG_CONSTANT = 'CARLA'

--select distinct pm.PERMIT_MASTER_ID,pm.PERMIT_TYPE_VALUE from APP_PERMIT_MASTER pm with(nolock) 
--join APP_PERMIT_MASTER_DOCUMENT pmd with(nolock) on pmd.PERMIT_MASTER_ID = pm.PERMIT_MASTER_ID and pmd.DOCUMENT_TYPE_VALUE = 'CARLA'

update itg_config_value set 
CONFIG_CONST_DESCRIPTION = 'Project Agreement with relevant local authorities : Contractual Agreement – Employer & Relevant Local Authority(If Applicable)' where  
CONFIG_CONSTANT = 'CARLA' and CONFIG_ID = 4011

--select * from APP_PERMIT_MASTER_DOCUMENT with(nolock) where DOCUMENT_TYPE_VALUE= 'CARLA' 

update APP_PERMIT_MASTER_DOCUMENT set IS_MANDATORY='N' where DOCUMENT_TYPE_VALUE= 'CARLA'