using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class PostMaster //partial class of PostMaster
    {
        //table structure of class

        public int SrNumber { get; set; }
        public int? PinCode { get; set; }
        public string? PostOffice { get; set; }
        public short? DistrictId { get; set; }
    }
}
