using System.ComponentModel.DataAnnotations;

namespace PSDMODULE.MACUAT
{
    public partial class StandinginstMst //partial class of StandinginstMst
    {
        //table structure of class

        [Key]
        public string? TddocId { get; set; }
        public string? SddocId { get; set; }
        public string? TrId { get; set; }
        public string? CustId { get; set; }
        public byte? TrModid { get; set; }
        public int? Amount { get; set; }
        public DateTime? StandDt { get; set; }
        public string? Userid { get; set; }
        public byte? Status { get; set; }
        public int? Branchid { get; set; }
        public DateTime? TraDt { get; set; }
        public DateTime? Frmdate { get; set; }
        public DateTime? Tdate { get; set; }
        public DateTime? Processdate { get; set; }
        public decimal? Totaltfr { get; set; }
        public byte? ModifyStatus { get; set; }

    }
}
