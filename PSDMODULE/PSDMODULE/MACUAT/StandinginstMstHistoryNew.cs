using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class StandinginstMstHistoryNew //partial class of StandinginstMstHistoryNew
    {
        //table structure of class

        public string? TddocId { get; set; }
        public string? SddocId { get; set; }
        public string? TrId { get; set; }
        public string? CustId { get; set; }
        public byte? TrModid { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? StandDt { get; set; }
        public string? Userid { get; set; }
        public int? DeletedBy { get; set; }
        public byte? Status { get; set; }
        public int? Branchid { get; set; }
        public DateTime? TraDt { get; set; }
        public DateTime? Frmdate { get; set; }
        public DateTime? Tdate { get; set; }
        public DateTime? Processdate { get; set; }
        public decimal? Totaltfr { get; set; }
    }
}
