using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Common
{
    public static class CommonConstant
    {
        public const bool DEFAULT_ACTIVE_NEW_USER = true;
        public const bool DEFAULT_ACTIVE_NEW_ROLE = true;
        public const bool DEFAULT_ACTIVE_WORKING_HOUR_SCHM = true;
        public const bool DEFAULT_HOLIDAY_SCHM = true;

        #region MASTER SEQUENCE
        public const string SEQUENCE_AGRMNT_NO = "AGRMNT_NO";
        public const string SEQUENCE_AGRMNT_NO_LEGACY = "AGR";
        public const string SEQUENCE_DEBTOR_NO = "DEBTOR_NO";
        public const string SEQUENCE_DEBTOR_NO_LEGACY = "DEBT";
        public const string PREFIX_AGRMNT_NO = "AGR";
        public const string PREFIX_DEBTOR_NO = "CUST";
        #endregion

        #region CONTRACT STATUS
        public const string CONTRACT_STAT_NEW = "NEW";
        public const string CONTRACT_STAT_PAP = "PAP";
        public const string CONTRACT_STAT_LIVE = "LIVE";
        public const string CONTRACT_STAT_REJ = "REJ";
        public const string CONTRACT_STAT_RRD = "RRD";
        #endregion

        #region APPROVAL
        public const string APPROVAL_STATUS_ACC = "Acc";
        public const string APPROVAL_STATUS_REJECT = "Reject";
        public const string PROCESS_KEY_AGRMNT_ORIGINATION = "AgrmntOrigination_Ammar";
        public const string WORKFLOW_OFFICE_CODE = "HO";
        public const string WORKFLOW_ROLE_CODE = "SUPUSR";
        public const string TESTING_EMAIL_DEBTOR_KEY = "AppCommonSettings:TestingEmailDebtor";
        #endregion

        #region RULE ENGINE
        public const string RULE_SET_DP = "DP_RULE_AMMAR";
        public const string RULE_OBJ_AGRMNT = "Agrmnt";
        public const string RULE_OBJ_RESULT_DP = "ResultDp";
        public const string DP_BEHAVIOUR_MIN = "MIN";
        public const string DP_BEHAVIOUR_MAX = "MAX";
        #endregion

        #region INTEGRATION
        public const string INTEGRATION_MAPPING_CODE_SEND_SLIK = "SLIK_OJK_SUBMISSION_AMMAR";
        public const string SEND_SLIK_EXCHANGE_NAME = "Queue:Queues:SendSlikData:ExchangeName";
        public const string SEND_SLIK_ROUTE_KEY = "Queue:Queues:SendSlikData:RouteKey";
        public const string SYSTEM_FROM = "AIT";
        #endregion
    }
}
