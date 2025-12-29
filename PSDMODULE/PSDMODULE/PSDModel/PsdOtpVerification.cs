namespace PSDMODULE.PSDModel
{
    public class PsdOtpVerification 
    {
        //partial class of PsdOtpVerification
        public int ReferenceId { get; set; }

        public byte? FirmId { get; set; }

        public int? BranchId { get; set; }

        public byte? ModuleId { get; set; }

        public string CustomerId { get; set; } = null!;

        public string? CustomerName { get; set; }

        public DateTime? VerificationDate { get; set; }

        public int? EmpCode { get; set; }

        public byte? IsOtpStatus { get; set; }

        public string? Reason { get; set; }
    }
}
