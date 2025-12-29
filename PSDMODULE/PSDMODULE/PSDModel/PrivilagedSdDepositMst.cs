using System;
using System.Collections.Generic;

namespace PSDMODULE.PSDModel;

public partial class PrivilagedSdDepositMst 
{
    //partial class of PrivilagedSdDepositMst
    public int FirmId { get; set; }

    public short BranchId { get; set; }

    public int ModuleId { get; set; }

    public string DepositId { get; set; } = null!;

    public string CustId { get; set; } = null!;

    public string? CustName { get; set; }

    public string DepositType { get; set; } = null!;

    public decimal DepositAmt { get; set; }

    public decimal IntRt { get; set; }

    public DateTime DepositDate { get; set; }

    public DateTime? TransactionDate { get; set; }

    public DateTime CloseDate { get; set; }

    public int? SchemeId { get; set; }

    public int? StatusId { get; set; }

    public int? Nominee { get; set; }

    public int TdsCode { get; set; }

    public int? Minor { get; set; }

    public int? IncentiveId { get; set; }

    public string? Citizen { get; set; }

    public decimal? Balance { get; set; }

    public int? Chqstatus { get; set; }

    public decimal? FinInterest { get; set; }

    public int? CategoryId { get; set; }

    public long? Mobilizer { get; set; }

    public int? IntTfrType { get; set; }

    public string? Lien { get; set; }
}
