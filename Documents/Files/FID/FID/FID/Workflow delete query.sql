Select * from itg_workflow_template


select* from  itg_workflow_template_element


ALTER TABLE itg_workflow_template_element
DROP COLUMN ELEMENT_GUID;

ALTER TABLE itg_workflow_template_element
ADD  ELEMENT_GUID Varchar(max);



