namespace PSDMODULE.PSDModelClass.withdrawal
{
    public class CashLimitApi : BaseData //class of CashLimitApi inherited from  basedata//

    {
        //requestclass

        public decimal Depositamount { get; set; }
        public string custid { get; set; }
        public string type { get; set; }
    }
}
