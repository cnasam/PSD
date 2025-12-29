namespace PSDMODULE.PSDModelClass.PostEmpCode
{
    public class PostEmpCodeData:BaseData
    {
        //dataclass of specified api

        public int firm_id { get; set; }
        public short branchid { get; set; }
        public string reason { get; set; }
        public string cust_id { get; set; }
        public int empcode { get; set; }
    }
}
