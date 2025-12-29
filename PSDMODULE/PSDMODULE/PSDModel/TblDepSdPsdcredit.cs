namespace PSDMODULE.PSDModel
{
    public class TblDepSdPsdcredit 
    {
        //partial class of TblDepSdPsdcredit
        public int FirmId { get; set; }

        public int BranchId { get; set; }

        public string DocId { get; set; } = null!;

        public string SdPsdNo { get; set; } = null!;

        public int ModuleId { get; set; }

        public decimal? CreditAmt { get; set; }

        public DateTime? TraDt { get; set; }

        public string? RemovedBy { get; set; }

        public string? RemovedDate { get; set; }

        public int? Status { get; set; }
    }
}
