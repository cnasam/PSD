namespace PSDMODULE.PSDModelClass.SortedChequeBounce
{
    public class SortedChequeBounceRequest: Request 
    {
        //class of SortedChequeBounceRequest inherited from basedata//

        public SortedChequeBounceRequest()
        {
            //request type of api
            SortedChequeBounceRequest.Requesttype = "SortedChequeBounceRequest";
        }
        public SortedChequeBounceApi Data { get=>(SortedChequeBounceApi)base.Data; set=>base.Data=(SortedChequeBounceApi)value; }
    }
}
