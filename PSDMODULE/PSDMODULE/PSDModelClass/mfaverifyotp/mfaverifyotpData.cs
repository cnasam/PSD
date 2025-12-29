namespace PSDMODULE.PSDModelClass.mfaverifyotp
{
    public class mfaverifyotpData:BaseData
    {
        //dataclass of specified api

        public string UserCode { get; set; }
        public string Cotp { get; set; }
        public string JwtToken { get; set; }
    }
}

