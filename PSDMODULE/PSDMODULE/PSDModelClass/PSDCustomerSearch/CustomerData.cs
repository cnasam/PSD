using System.Text.Json.Serialization;

namespace PSDMODULE.PSDModelClass.PSDCustomerSearch
{
    public class CustomerData 
    {
        //class of CustomerData//

        [JsonPropertyName("customerName")]//json property of customername//
        public string CustomerName { get; set; }

        [JsonPropertyName("customerId")]
        public string CustomerId { get; set; }

        [JsonPropertyName("customerAddress")]
        public string CustomerAddress { get; set; }

        [JsonPropertyName("locality")]
        public string Locality { get; set; }

        [JsonPropertyName("firmID")]
        public int FirmID { get; set; }

        [JsonPropertyName("branchID")]
        public int BranchID { get; set; }

        [JsonPropertyName("cardNumber")]
        public object CardNumber { get; set; }

        [JsonPropertyName("customerPhone1")]
        public string CustomerPhone1 { get; set; }

        [JsonPropertyName("customerPhone2")]
        public string CustomerPhone2 { get; set; }

        [JsonPropertyName("shareCount")]
        public int ShareCount { get; set; }
    }
}
