using PSDMODULE.PSDModelClass.mfaqrgenerationint;

namespace PSDMODULE.PSDModelClass.mfaconfirmotp
{
    public class mfaconfirmotpReq: Request
    {
        public mfaconfirmotpReq()
        {
            //requesttype of request class

            Requesttype = "mfaconfirmotpRequest";
        }
        public mfaconfirmotpApi Data { get => (mfaconfirmotpApi)base.Data; set => base.Data = (mfaconfirmotpApi)value; }

    }

}
