using System;
using System.Collections.Generic;

namespace PSDMODULE.Model46
{
    public partial class IntTfr //partial class of IntTfr
    {
        //table structure of class

        public string? DocId { get; set; }
        public string? TrId { get; set; }
        public int? TrModid { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? StandDt { get; set; }
        public DateTime? ChangedDt { get; set; }
        public string? TransferInstr { get; set; }
        public short? ToBranch { get; set; }
    }
}
