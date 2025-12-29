using customerSdmodule.ModelClass;

namespace PSDMODULE.PSDModelClass.PSDAccountOpening
{
    public class PSDAccountUpdationData : OnlineBaseData
    {
        //data class of api

        public string PSDAccountNumber { get; set; }
        public string CustomerId { get; set; }
    }
}
