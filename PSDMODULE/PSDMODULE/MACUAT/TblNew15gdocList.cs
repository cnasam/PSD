using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class TblNew15gdocList //partial class of TblNew15gdocList
    {
        //table structure of class

        public string? New15gId { get; set; }
        public string? PanNo { get; set; }
        public string? CustomerId { get; set; }
        public string? DocId { get; set; }
        public string? FinYear { get; set; }
        public string? FirmId { get; set; }
        public string? BranchId { get; set; }
        public DateTime? DefinedDate { get; set; }
        public string? DefinedUser { get; set; }
    }
}
