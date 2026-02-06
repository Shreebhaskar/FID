deLETE FROM itg_workflow_template_element_properties WHERE
WORKFLOW_TEMPLATE_ELEMENT_ID IN(SELECT WORKFLOW_TEMPLATE_ELEMENT_ID FROM itg_workflow_template_element
WHERE WORKFLOW_SET_ID IN(SELECT WORKFLOW_SET_ID FROM itg_workflow_set WHERE WORKFLOW_TEMPLATE_ID 
IN(select WORKFLOW_TEMPLATE_ID from itg_workflow_template where GUID ='d890cd82-c214-4aec-a217-e2ea91b5bb27')))

DELETE FROM itg_workflow_template_element WHERE WORKFLOW_SET_ID IN(SELECT WORKFLOW_SET_ID FROM itg_workflow_set 
WHERE WORKFLOW_TEMPLATE_ID IN(select WORKFLOW_TEMPLATE_ID from itg_workflow_template where  
GUID ='d890cd82-c214-4aec-a217-e2ea91b5bb27')) DELETE FROM itg_workflow_set WHERE WORKFLOW_TEMPLATE_ID 
IN(select WORKFLOW_TEMPLATE_ID from itg_workflow_template where  GUID ='40a8e110-c2fe-47f5-b868-4a5e99d54427') 

DELETE from itg_workflow_template where GUID ='40a8e110-c2fe-47f5-b868-4a5e99d54427'