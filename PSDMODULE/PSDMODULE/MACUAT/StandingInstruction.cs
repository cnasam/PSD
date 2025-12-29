using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class StandingInstruction //partial class of StandingInstruction
    {
        //table structure of class

        public string DocId { get; set; } = null!;
        public decimal StndAmt { get; set; }
        public string TransTo { get; set; } = null!;
        public DateTime? TransDt { get; set; }
        public string Status { get; set; } = null!;
        public DateTime? TraDt { get; set; }
    }
}
