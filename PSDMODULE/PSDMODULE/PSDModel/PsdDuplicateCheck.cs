using System;
using System.Collections.Generic;

namespace PSDMODULE.PSDModel
{
    public partial class PsdDuplicateCheck 
    {
        //partial class of PsdDuplicateCheck
        public string DepositId { get; set; } = null!;
        public string CustId { get; set; } = null!;
        public string Type { get; set; } = null!;
        public decimal DepositAmont { get; set; }
        public DateTime TraDt { get; set; }
    }
}
