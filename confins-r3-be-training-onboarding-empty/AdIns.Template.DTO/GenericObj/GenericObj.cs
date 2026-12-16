using System.Collections.Generic;
using AdIns.Core.GenericApi.Dto;

namespace AdIns.Template.DTO.GenericObj
{
    public class ReqByIdWithIncludeObj
    {
        public long Id { get; set; }
        public List<string> IncludeProperties { get; set; }
    }

    public class ReqByTrxNoWithIncludeObj
    {
        public string TrxNo { get; set; }
        public List<string> IncludeProperties { get; set; }
    }

    public class ReqSendObjectToRmqByUniqueNoObj
    {
        public string TrxNo { get; set; }
        public string ExchangeName { get; set; }
        public string MappingCode { get; set; }
        public List<string> IncludeProperties { get; set; }
    }

    public class ReqByTrxNoObj
    {
        public string TrxNo { get; set; }
    }

    public class ListKeyAndValueWithIncludeObj
    {
        public List<KeyAndValueObj> ListKeyValue { get; set; }
        public List<string> IncludeProperties { get; set; }
    }

    public class ReqKeyAndValueObj
    {
        public string Key { get; set; }
        public string Operator { get; set; }
        public string Value { get; set; }
        public List<string> IncludeProperties { get; set; }
    }

    public class ReqByTrxNoWithIncludeAndRmqObj
    {
        public string TrxNo { get; set; }
        public string ColumnName { get; set; }
        public string ExchangeName { get; set; }
        public string MappingCode { get; set; }
        public List<string> IncludeProperties { get; set; }
    }

    public class ReqGenericReserveJournalObj
    {
        public string TransactionNo { get; set; }
        public string ColumnName { get; set; }
        public string TrxCodeJournal { get; set; }
    }

    public class ReqSendTrxNoMapByUniqueNoObj
    {
        public string Key { get; set; }
        public string Operator { get; set; }
        public string Value { get; set; }
        public string ExchangeName { get; set; }
        public string IntMapCode { get; set; }
        public List<string> IncludeProperties { get; set; }
    }
}
