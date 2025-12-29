using System;
using System.Collections.Generic;

namespace PSDMODULE.PSDModel;

public partial class GeneralParameter 
{
    //partial class of GeneralParameter
    public int FirmId { get; set; }

    public int ParmtrId { get; set; }

    public string? ParmtrName { get; set; }

    public string? ParmtrValue { get; set; }

    public int ModuleId { get; set; }

    public string? AccountType { get; set; }

    public string? SubLedger { get; set; }
}
