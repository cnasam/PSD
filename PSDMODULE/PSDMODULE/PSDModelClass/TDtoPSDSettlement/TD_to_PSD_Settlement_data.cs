
namespace PSDMODULE.PSDModelClass.TDtoPSDSettlement
{
    public class TD_to_PSD_Settlement_data : BaseData 
    {
        //class of  TD_to_PSD_Settlement_data inherited from basedata//
        public string td_docid { get; set; }
        public string psd_docid { get; set; }
        public string brid_td { get; set; }
        public string brid_psd { get; set; }
        public decimal interest { get; set; }
       
        public decimal tds { get; set; }
        public decimal tds_int { get; set; }
        public decimal settlementamt { get; set; }
        public string usrid { get; set; }
        public decimal roundoff { get; set; }
        public string renewdocid { get; set; }
        public decimal renewamount { get; set; }
        public string deptype { get; set; }
    }
}
