select * from APP_PERMIT_MASTER_APPLICATION_DECLARATION with(nolock) where DECLARATION like '%<div>%' and 
DECLARATION like'%signed employer contract document%'

delete from APP_PERMIT_MASTER_APPLICATION_DECLARATION where DECLARATION like '%<div>%' and 
DECLARATION like'%signed employer contract document%'


IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WPLT1' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='EXERG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WPLT1' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','EXERG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;
IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WPLT1' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WPLT1' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','NEWRG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;


IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WP3YA' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='EXERG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WP3YA' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','EXERG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;
IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WP3YA' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='WP3YA' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','NEWRG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;

IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OSEAS' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='EXERG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OSEAS' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','EXERG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;
IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OSEAS' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OSEAS' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','NEWRG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;


IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='NGOS' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='EXERG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='NGOS' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','EXERG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;
IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='NGOS' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='NGOS' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','NEWRG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;

IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='MCFHV' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='EXERG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='MCFHV' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','EXERG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;
IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='MCFHV' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='MCFHV' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','NEWRG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;

IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OVEE1' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='EXERG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OVEE1' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','EXERG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;
IF NOT EXISTS(SELECT * FROM APP_PERMIT_MASTER_APPLICATION_DECLARATION WHERE PERMIT_MASTER_ID= (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OVEE1' and PERMIT_TYPE_ID=4012)and APPLICATION_TYPE_VALUE='NEWRG' AND DECLARATION='<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>' and DECLARATION_BY_VALUE='EMPLR') BEGIN INSERT INTO APP_PERMIT_MASTER_APPLICATION_DECLARATION( [PERMIT_MASTER_ID],[DECLARATION],[APPLICATION_TYPE_ID] ,[APPLICATION_TYPE_VALUE],[EXPEMPTED_FOR_QUALIFIED_EMPLOYER],
[DECLARATION_BY_ID],[DECLARATION_BY_VALUE],
[IS_MANDATORY],[IS_DEFAULT] ,[START_DATE],[END_DATE],[CREATED_BY],[CREATED_DATE],[MODIFIED_BY],[MODIFIED_DATE],[DELETED_FLAG],[UPDATE_SEQ],[REFERENCE_ID]) SELECT (SELECT PERMIT_MASTER_ID FROM APP_PERMIT_MASTER WHERE PERMIT_TYPE_VALUE='OVEE1' and PERMIT_TYPE_ID=4012),'<div><b>We declare that following information are covered in the signed employer contract document:</b></div>
<ol>
  <li>Term of Contract</li>
  <li>Entitlements</li>
  <li>Disciplinary Process</li>
  <li>Termination Procedure</li>
  <li>Grievance Process</li>
  <li>Duration of Contract</li>
  <li>Repatriation Process <br>
    <div class=pt8>
      We agree to make arrangements for repatriation of the workers after the completion of the employment contract or
      in
      case of termination of contracts or resignation of the worker.
    </div>
  </li>
</ol>','4021','NEWRG','N','4001','EMPLR','Y','Y',GETDATE(),'', 'ADMIN',GETDATE(),'ADMIN',GETDATE(),'N',0,0;END;