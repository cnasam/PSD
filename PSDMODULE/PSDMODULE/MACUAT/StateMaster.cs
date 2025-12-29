using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class StateMaster //partial class of StateMaster
    {
        //table structure of class

        public byte StateId { get; set; }
        public string StateName { get; set; } = null!;
        public short CountryId { get; set; }
        public string? StateAbbr { get; set; }
        public string? StateCode { get; set; }
    }
}
