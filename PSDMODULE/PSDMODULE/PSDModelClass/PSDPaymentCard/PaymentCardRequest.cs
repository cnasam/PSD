using PSDMODULE.PSDModelClass.PaymentCard;

namespace PSDMODULE.PSDModelClass.PSDPaymentCard
{
    public class PaymentCardRequest: Request //request class of  PaymentCardRequest inherited from request//
    {
        //class name same as constructor name//

        public PaymentCardRequest()
        {
            //requesttype of request class
            PaymentCardRequest.Requesttype = "PaymentCard";
        }

        public PaymentcardApi Data { get => (PaymentcardApi)base.Data; set => base.Data = (PaymentcardApi)value; }
    }
}
