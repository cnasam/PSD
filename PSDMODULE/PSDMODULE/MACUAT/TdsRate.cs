namespace PSDMODULE.MACUAT
{
    public partial class TdsRate //partial class of TdsRate
    {
        //table structure of class

        public byte? TypeId { get; set; }
        public string? Description { get; set; }
        public decimal? TdsRate1 { get; set; }
        public DateTime? FromDate { get; set; }
        public decimal? SurCharge { get; set; }
        public DateTime ToDt { get; set; }
        public bool? DepTyp { get; set; }
        public byte? CategoryId { get; set; }
    }
}
