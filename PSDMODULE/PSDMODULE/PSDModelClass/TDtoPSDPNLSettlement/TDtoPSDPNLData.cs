namespace PSDMODULE.PSDModelClass.TDtoPSDPNLSettlement
{
    public class TDtoPSDPNLData : BaseData 

    {
        //class of TDtoPSDPNLData inherited from BaseData//

        public decimal Amount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal RoundingDiff { get; set; }
        public decimal OverdueAmount { get; set; }
        public string pnlnumber { get; set; }

        public short td_brid { get; set; }
        public short psd_brid { get; set; }
        public string userid { get; set; }
        public int OverDueStatus { get; set; }

        public string psd_docid { get; set; }
    }
}
