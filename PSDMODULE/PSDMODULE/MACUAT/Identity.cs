using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class Identity //partial class of Identity
    {
        //table structure of class

        public byte? IdentityId { get; set; }
        public string? IdentityName { get; set; }
        public bool? Status { get; set; }
    }
}
