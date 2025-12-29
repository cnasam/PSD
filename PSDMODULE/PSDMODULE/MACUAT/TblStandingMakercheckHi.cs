using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class TblStandingMakercheckHi //partial class of TblStandingMakercheckHi
    {
        //table structure of class

        public string? DocId { get; set; }
        public string TrId { get; set; } = null!;
        public byte? TrModid { get; set; }
        public int Amount { get; set; }
        public DateTime? StandDt { get; set; }
        public DateTime? ChangedDt { get; set; }
        public int? ToBranch { get; set; }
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
        public DateTime? TraDt { get; set; }
    }
}
