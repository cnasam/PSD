using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class DepmAll //partial class of DepmAll
    {
        //table structure of class

        public short? ModuleId { get; set; }
        public string? DepositId { get; set; }
        public string? CustName { get; set; }
        public string? CustId { get; set; }
        public decimal? DepositAmt { get; set; }
        public string? DepositType { get; set; }
        public DateTime? DepositDate { get; set; }
        public decimal? FinInterest { get; set; }
        public short? TdsCode { get; set; }
        public int? TdsStatus { get; set; }
        public int? StatusId { get; set; }
        public int? BranchId { get; set; }
    }
}
