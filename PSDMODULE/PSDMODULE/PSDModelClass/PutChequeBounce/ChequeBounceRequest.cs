namespace PSDMODULE.PSDModelClass.PutChequeBounce
{
    public class ChequeBounceRequest: Request //class of ChequeBounceRequest and inherited from Request//
    {
        public  ChequeBounceRequest()
        {
            //requesttype of request class

            ChequeBounceRequest.Requesttype = "ChequeBounceRequest";

        }
        public ChequeBounceApi Data { get=>(ChequeBounceApi)base.Data; set=>base.Data=(ChequeBounceApi)value; }
    }
}
