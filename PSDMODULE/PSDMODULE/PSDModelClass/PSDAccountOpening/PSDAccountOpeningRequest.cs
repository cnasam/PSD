

namespace PSDMODULE.PSDModelClass.PSDAccountOpening
{
    public class PSDAccountOpeningRequest : Request
    {
        public PSDAccountOpeningRequest()
        {
            //requesttype of request class
            PSDAccountOpeningRequest.Requesttype = "PSDAccountOpening";

        }
        public PSDAccountOpeningApi Data { get => (PSDAccountOpeningApi)base.Data; set => base.Data = (PSDAccountOpeningApi)value; }

    }
}
