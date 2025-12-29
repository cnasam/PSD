namespace PSDMODULE.PSDModelClass.mfaverifyotp
{
    public class verifyotpData: mfaBaseData
    {
        //dataclass of specified api

        public string UserCode { get; set; }
        public string Cotp { get; set; }
    }
}
