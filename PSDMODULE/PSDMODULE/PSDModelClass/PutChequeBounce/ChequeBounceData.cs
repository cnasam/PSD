namespace PSDMODULE.PSDModelClass.PutChequeBounce
{
    public class ChequeBounceData: BaseData//class of ChequeBounceData inherited from basedata//
    {
        //dataclass of specified api

        public string chequeNo { get; set; }
        public string depositId { get; set; }
        public int EmpId { get; set; }
        public string RejectReason { get; set; }
        public int sequenceNo { get; set; }


    }
}
