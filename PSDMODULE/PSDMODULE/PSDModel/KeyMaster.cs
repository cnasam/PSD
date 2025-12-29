using System;
using System.Collections.Generic;

namespace PSDMODULE.PSDModel;

public partial class KeyMaster 
{
    //partial class of KeyMaster
    public int FirmId { get; set; }

    public int BranchId { get; set; }

    public int ModuleId { get; set; }

    public int KeyId { get; set; }

    public string? Value { get; set; }

    public string? Description { get; set; }
}
