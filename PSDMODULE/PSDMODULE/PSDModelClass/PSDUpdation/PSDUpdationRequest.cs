using PSDMODULE.PSDModelClass.PSDAccountOpening;

namespace PSDMODULE.PSDModelClass.PSDUpdation
{
    public class PSDUpdationRequest : Request 
    {//class name same as construct name with requestype//

        public PSDUpdationRequest()
        {
            //requesttype of request class

            PSDUpdationRequest.Requesttype = "PSDUpdation";

        }
        public PSDUpdationApi Data { get => (PSDUpdationApi)base.Data; set => base.Data = (PSDUpdationApi)value; }

    }
}

