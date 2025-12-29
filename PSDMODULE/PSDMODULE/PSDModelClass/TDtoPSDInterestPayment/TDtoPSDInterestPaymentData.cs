namespace PSDMODULE.PSDModelClass.TDtoPSDInterestPayment
{
    public class TDtoPSDInterestPaymentData : BaseData 
    {
        //class of TDtoPSDInterestPaymentData inherited from basedata//

        public string td_docid { get; set; }
        public string psd_docid { get; set; }
        public string brid_td { get; set; }
        public string brid_psd { get; set; }
        // public string interest { get; set; }

        public string usrid { get; set; }

        public List<interestpaymentdata> Data { get; set; }
    }
}

public class interestpaymentdata 
{
    //class of interestpaymentdata//
    public string docId { get; set; }
    public decimal amt { get; set; }

}
