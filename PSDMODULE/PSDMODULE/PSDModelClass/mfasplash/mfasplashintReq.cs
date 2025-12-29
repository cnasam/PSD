namespace PSDMODULE.PSDModelClass.mfasplash
{
    public class mfasplashintReq : Request
    {
        public mfasplashintReq()
        {
            //requesttype of request class

            Requesttype = "mfasplashintRequest";
        }
        public mfasplashintApi Data { get => (mfasplashintApi)base.Data; set => base.Data = (mfasplashintApi)value; }

    }
}
