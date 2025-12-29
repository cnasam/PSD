namespace PSDMODULE.PSDModelClass.PSDCustomerStatement
{
    public class transactionClass
    {
        //request class of api
        public int? TransId { get; set; }
        public DateTime? TraDt { get; set; }
        public string Descr { get; set; }
        public decimal? debit { get; set; }
        public decimal? credit { get; set; }

        public decimal balance { get; set; }
    }
}
