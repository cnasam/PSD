using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class DistrictMaster //partial class of DistrictMaster
    {
        //table structure of class

        public short? DistrictId { get; set; }
        public string? DistrictName { get; set; }
        public byte? StateId { get; set; }
    }
}
