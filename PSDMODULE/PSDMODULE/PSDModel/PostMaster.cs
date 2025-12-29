using System;
using System.Collections.Generic;

namespace PSDMODULE.PSDModel
{
    public partial class PostMaster 
    {
        //partial class of PostMaster
        public int SrNumber { get; set; }
        public int? PinCode { get; set; }
        public string? PostOffice { get; set; }
        public short? DistrictId { get; set; }
    }
}
