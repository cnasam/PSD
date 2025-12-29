namespace PSDMODULE.PSDModelClass.ApplicationFormReprint
{
    public class PsdReprintRequest : Request 
    {
        // PsdReprintRequest class
        public PsdReprintRequest()
        {
            //requesttype of request class

            Requesttype = "ApplicationReprintRequest";
        }

        public PsdReprintApi Data { get=>(PsdReprintApi)base.Data; set=>base.Data=(PsdReprintApi)value; }
    }
}
