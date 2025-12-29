using PSDMODULE.PSDModelClass.mfaqrgenerationint;

namespace PSDMODULE.PSDModelClass.mfaverifyotp
{
    public class mfaverifyotpReq: Request
    {
        public mfaverifyotpReq()
        {
            //requesttype of request class

            Requesttype = "mfaverifyotpRequest";
        }
        public mfaverifyotpApi Data { get => (mfaverifyotpApi)base.Data; set => base.Data = (mfaverifyotpApi)value; }

    }
}

