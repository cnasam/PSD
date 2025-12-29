
using customerSdmodule.ModelClass;

namespace PSDMODULE.PSDModelClass.PSDAccountOpening
{
    public class PSDAccountOpeningData : OnlineBaseData
    {
        //dataclass of specified api

        public string CustomerId {  get; set; }
        public string CustomerName { get; set; }
        public int BranchId { get; set; }
        public int FirmId { get; set;}
        public string UserId { get; set;}
        public int Paymode { get; set;}
       
        public int Accountno { get; set;}
       


    }
}
