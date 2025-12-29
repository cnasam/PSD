using PSDMODULE.PSDModelClass.Deposit;

namespace PSDMODULE.PSDModelClass.Payment_Release
{
    public class PaymentReleaseRequest : Request
    {
        public PaymentReleaseRequest()
        {
            //requesttype of request class

            Requesttype = "PaymentReleaseRequest";
        }
        public PaymentReleaseApi Data { get => (PaymentReleaseApi)base.Data; set => base.Data = (PaymentReleaseApi)value; }

    }
}
