using PSDMODULE.PSDModelClass.mfasplash;

namespace PSDMODULE.PSDModelClass.mfaqrgenerationint
{
    public class mfaqrgenerationintReq : Request
    {
        public mfaqrgenerationintReq()
        {
            //requesttype of request class
            Requesttype = "mfaqrgenerationintRequest";
        }
        public mfaqrgenerationintAPI Data { get => (mfaqrgenerationintAPI)base.Data; set => base.Data = (mfaqrgenerationintAPI)value; }

    }
}
