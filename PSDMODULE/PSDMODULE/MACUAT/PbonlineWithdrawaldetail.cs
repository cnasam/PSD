using System;
using System.Collections.Generic;

namespace PSDMODULE.Model
{
    public partial class PbonlineWithdrawaldetail //partial class of PbonlineWithdrawaldetail
    {
        //table structure of class

        public string? BeneficiaryMobileno { get; set; }
        public string? BeneficiaryMmid { get; set; }
        public string? BeneficiaryAccountno { get; set; }
        public string? IfscCode { get; set; }
        public decimal? Amount { get; set; }
        public string? Remarks { get; set; }
        public byte? Status { get; set; }
        public string? TransactionReferenceNo { get; set; }
        public string? DocId { get; set; }
        public string? CustId { get; set; }
        public DateTime? TraDt { get; set; }
        public string? DebitAccountNo { get; set; }
        public string? DebitNarration { get; set; }
        public string? BeneficiaryName { get; set; }
        public string? SequenceNo { get; set; }
        public int? BrTransid { get; set; }
        public int? HoTransid { get; set; }
        public string? FileName { get; set; }
        public byte? ModuleId { get; set; }
        public decimal? Charge { get; set; }
        public decimal? ServiceTax { get; set; }
        public bool? TraFlag { get; set; }
        public bool? AppFlg { get; set; }
        public byte? InitialStatus { get; set; }
        public string? XmlString { get; set; }
        public string? StatusCode { get; set; }
        public string? SubStatusCode { get; set; }
        public string? Reason { get; set; }
        public string? Bank { get; set; }
        public DateTime? TransactionTime { get; set; }
    }
}
