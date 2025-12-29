namespace PSDMODULE.PSDModelClass.mfaconfirmotp
{
    public class mfaconfirmotpData: mfaBaseData
    {
        //dataclass of specified api
        public string UserCode { get; set; }
        public string Cotp { get; set; }
        public string JwtToken { get; set; }

    }
}
