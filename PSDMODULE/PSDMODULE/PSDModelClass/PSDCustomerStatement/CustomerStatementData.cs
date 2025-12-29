namespace PSDMODULE.PSDModelClass.PSDCustomerStatement
{
    public class CustomerStatementData:BaseData
    {
        //dataclass of specified api

        private string _CustomerID;
        private string _AccountNumber;
        private string _fromDate;
        private string _toDate;

        public string CustomerID { get => _CustomerID; set => _CustomerID = value; } //with set and get property//
        public string AccountNumber { get => _AccountNumber; set => _AccountNumber = value; } //with set and get property//
        public string fromDate { get => _fromDate; set => _fromDate = value; } //with set and get property//
        public string toDate { get => _toDate; set => _toDate = value; } //with set and get property//
    }
}
