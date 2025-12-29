using System;
using System.Collections.Generic;

namespace PSDMODULE.MACUAT;

public partial class EmployeeMaster //partial class of EmployeeMaster
{
    //table structure of class

    public int BranchId { get; set; }

    public int? FirmId { get; set; }

    public int EmpCode { get; set; }

    public string? EmpName { get; set; }

    public byte? StatusId { get; set; }

    public short? ShiftId { get; set; }

    public DateTime? JoinDt { get; set; }

    public short? AccessId { get; set; }

    public short? DesignationId { get; set; }

    public short? DepartmentId { get; set; }

    public string? TaxFlag { get; set; }

    public string? PfFlag { get; set; }

    public string? GratiFlag { get; set; }

    public string? MediclaimFlag { get; set; }

    public string? BondFlag { get; set; }

    public string? DaFlag { get; set; }

    public string? EsiFlag { get; set; }

    public decimal? SecurityDep { get; set; }

    public decimal? PaidAmt { get; set; }

    public decimal? BasicPay { get; set; }

    public byte? EmpType { get; set; }

    public DateTime? BasicDt { get; set; }

    public short? PostId { get; set; }

    public byte? GradeId { get; set; }

    public short? Category { get; set; }

    public short? BlockId { get; set; }

    public byte? Rejoining { get; set; }

    public byte? StampPaper { get; set; }

    public string? Password { get; set; }
}
