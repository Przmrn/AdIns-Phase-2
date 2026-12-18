using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.RabbitMQ
{
    public class SlikDataObj
    {
        public string AgreementNumber { get; set; }
        public string DebtorNumber { get; set; }
        public string NamaDebtor { get; set; }
        public string NoKtp { get; set; }
        public string Alamat { get; set; }
        public decimal BesarGaji { get; set; }
        public string NomorTelp { get; set; }
        public string Email { get; set; }
        public string AssetInfo { get; set; }
        public string AgreementDate { get; set; }
        public int Tenor { get; set; }
        public decimal InterestRate { get; set; }
        public decimal NtfAmt { get; set; }
        public decimal InstAmt { get; set; }
        public decimal OsPrincipalAmt { get; set; }
        public decimal OsInterestAmt { get; set; }
        public decimal OsInstallmentAmt { get; set; }
        public string ContractStat { get; set; }
    }
}
