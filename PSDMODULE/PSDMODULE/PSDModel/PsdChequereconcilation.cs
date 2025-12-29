namespace PSDMODULE.PSDModel
{
    public partial class PsdChequereconcilation 
    {
        //partial class of PsdChequereconcilation
        public int? FirmId { get; set; }

         public int? BranchId { get; set; }
        public string? Chequeno { get; set; } = null!;
        public string? CustomerName { get; set; }
        public string? CustomerBank { get; set; }
        public DateTime? ChqSubmiteDate { get; set; }
        public decimal? Amount { get; set; }
        public string? DepositId { get; set; }
        public string? SubsidiarybankAccountno { get; set; }
        public string? SubsidiarybankName { get; set; }
        public int EmployeeCode { get; set; }
        public DateTime? EmployeeVerifyDate { get; set; }
        public int? StatusId { get; set; }
        public DateTime? RealizationDate { get; set; }
        public int? BhId { get; set; }
        public DateTime? BhVerifyDate { get; set; }
        public int? AbhId { get; set; }
        public DateTime? AbhVerifyDate { get; set; }
        public string? RejectReason { get; set; }
        public int? ChequeSeq { get; set; }
        public DateTime? ChequeCleardt { get; set; }
        public int? BranchbankId { get; set; }
        public int? ModuleId { get; set; }

    }
}
