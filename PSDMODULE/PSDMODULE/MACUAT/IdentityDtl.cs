using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT
{
    public partial class IdentityDtl //partial class of IdentityDtl
    {
        //table structure of class

        public byte? IdentityId { get; set; }
        public string? IdNumber { get; set; }
        public DateTime? IssueDt { get; set; }
        public DateTime? ExpDt { get; set; }
        public string? IssuePlce { get; set; }
        public string? Descr { get; set; }
        public string CustId { get; set; } = null!;
        public bool? ExserviceStatus { get; set; }
        public string? PensionOrder { get; set; }
        public byte? AddressProof { get; set; }
        public int? ModiUser { get; set; }
        public byte? Kycof { get; set; }
    }
}
