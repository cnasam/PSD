namespace PSDMODULE.PSDModelClass.TDtoPSDInterestPayment
{
    public class TDtoPSDInterestPaymentRequest : Request
    {
        public TDtoPSDInterestPaymentRequest()
        {
            //requesetype of requestclass

            TDtoPSDInterestPaymentRequest.Requesttype = "TDtoPSDInterestPaymentRequest";
        }
        public TDtoPSDInterestPaymentApi Data { get => (TDtoPSDInterestPaymentApi)base.Data; set => base.Data = (TDtoPSDInterestPaymentApi)value; }    
    }
}
