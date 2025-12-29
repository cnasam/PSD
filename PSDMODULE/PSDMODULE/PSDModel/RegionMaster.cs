namespace PSDMODULE.PSDModel
{
    public partial class RegionMaster 
    {
        //partial class of RegionMaster
        public int RegId { get; set; }

        public string RegName { get; set; } = null!;

        public string? HeadName { get; set; }

        public int? HeadId { get; set; }

        public string? Reg { get; set; }

        public int? DispId { get; set; }

        public int? Afrh { get; set; }

        public int? IaTourHead { get; set; }

        public int? StoreHead { get; set; }

        public int? RhHr { get; set; }

        public int? RhOp { get; set; }

        public int? RhMt { get; set; }

        public int? IaSupportHead { get; set; }

        public int? Ophead { get; set; }

        public int? FirmId { get; set; }
    }
}
