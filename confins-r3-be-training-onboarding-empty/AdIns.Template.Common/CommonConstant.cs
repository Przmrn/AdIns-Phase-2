using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Common
{
    public static class CommonConstant
    {
        public const string CONTRACT_STAT_NEW = "NEW";
        public const string CONTRACT_STAT_PAP = "PAP";
        public const string CONTRACT_STAT_LIVE = "LIVE";
        public const string CONTRACT_STAT_REJ = "REJ";
        public const string CONTRACT_STAT_RRD = "RRD";
        public const string PAYMENT_ALLOCATION_INST_AMT = "INST_AMT";
        public const string PAYMENT_ALLOCATION_LC = "LC";
        public const string ACTIVITY_RESULT_SUCCESS = "Success";
        public const string ACTIVITY_RESULT_FAILED = "Failed";
        public const string APPROVAL_STATUS_ACC = "Acc";
        public const string APPROVAL_STATUS_REJECT = "Reject";
        public const string MASTER_SEQ_CODE_AGRMNT_NO = "AGRMNT_NO";
        public const string AGRMNT_NO_PREFIX = "AGR";
        public const string AGRMNT_NO_DATE_FORMAT = "yyyyMMdd";
        public const string AGRMNT_NO_SEQ_FORMAT = "D5";
        public const string MASTER_SEQ_CODE_DEBTOR_NO = "DEBTOR_NO";
        public const string DEBTOR_NO_PREFIX = "CUST";
        public const string DEBTOR_NO_SEQ_FORMAT = "D5";

        public const string RULE_SET_DP = "DP_RULE_AMMAR";
        public const string RULE_DATA_OBJ_AGRMNT = "Agrmnt";
        public const string RULE_DATA_OBJ_RESULT_DP = "ResultDp";
        public const string RULE_BEHAVIOUR_MIN = "MIN";
        public const string RULE_BEHAVIOUR_MAX = "MAX";

        public const string WF_PROCESS_KEY_AGRMNT_ORIGINATION = "AgrmntOrigination_Ammar";
        public const string WF_OFFICE_CODE = "HO";
        public const string WF_ROLE_CODE = "SUPUSR";
        public const string WF_PARAM_EMAIL_DEBTOR = "EmailDebtor";
        public const string WF_PARAM_AGREEMENT_NO = "AgreementNo";
        public const string WF_PARAM_STATUS = "Status";

        public const string INTEGRATION_MAPPING_CODE_SLIK_OJK = "MAP_SLIK_Ammar";
        public const string SYSTEM_FROM = "AIT";
        public const string SEND_SLIK_DATA_EXCHANGE_NAME = "ConnectionStrings:Queues:SendSlikData_Ammar:ExchangeName";
        public const string SEND_SLIK_DATA_ROUTE_KEY = "ConnectionStrings:Queues:SendSlikData_Ammar:RouteKey";

        public const bool DEFAULT_ACTIVE_NEW_USER = true;
        public const bool DEFAULT_ACTIVE_NEW_ROLE = true;
        public const bool DEFAULT_ACTIVE_WORKING_HOUR_SCHM = true;
        public const bool DEFAULT_HOLIDAY_SCHM = true;
    }
}
