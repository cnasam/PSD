using System.ComponentModel.DataAnnotations;

namespace PSDMODULE.MACUAT
{
    public partial class TblStandingMakercheck //partial class of TblStandingMakercheck
    {
        //table structure of class

        [Key]
        public string? DocId { get; set; }
        [Key]
        public string TrId { get; set; } = null!;
        public byte? TrModid { get; set; }
        [Key]
        public int Amount { get; set; }
        [Key]
        public DateTime? StandDt { get; set; }
        public DateTime? ChangedDt { get; set; }
        public int? ToBranch { get; set; }
        public string? Userid { get; set; }
        public decimal Status { get; set; }
        public string CustId { get; set; } = null!;
        public string? Remarks { get; set; }
        public DateTime? RejectDt { get; set; }
        public DateTime? Fromdate { get; set; }
        public DateTime? Todate { get; set; }
        public string? Descr { get; set; }
        public string? MUserid { get; set; }
        public DateTime? MTradt { get; set; }
        public string? CUserid { get; set; }
        public DateTime? CTradt { get; set; }
        public string? RUserid { get; set; }
        [Key]
        public int? Ref_Id { get; set; }
        public int? BranchId { get; set; }

        public byte? NoOccurance { get; set; }

    }
}

