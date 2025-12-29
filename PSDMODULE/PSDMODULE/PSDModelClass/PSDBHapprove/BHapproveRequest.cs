using PSDMODULE.PSDModelClass.PaymentCard;
using PSDMODULE.PSDModelClass.PSDPaymentCard;

namespace PSDMODULE.PSDModelClass.PSDBHapprove
{
    public class BHapproveRequest: Request //class of BHapproveRequest inherited from Request//
    {
        //constructor name same as class name//
        public BHapproveRequest()
        {
            //requesttype of request class

            BHapproveRequest.Requesttype = "BHapprove";
        }

        public BHapproveApi Data { get => (BHapproveApi)base.Data; set => base.Data = (BHapproveApi)value; }
    }
}
