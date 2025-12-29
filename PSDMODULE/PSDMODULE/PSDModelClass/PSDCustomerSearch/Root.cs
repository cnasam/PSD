using System.Text.Json.Serialization;

namespace PSDMODULE.PSDModelClass.PSDCustomerSearch
{
    public class Root
    {
        //root class

        [JsonPropertyName("neftdetails")]
        public object Neftdetails { get; set; }

        [JsonPropertyName("customerdata")]
        public CustomerData CustomerData { get; set; }

        [JsonPropertyName("customerDetails")]
        public object CustomerDetails { get; set; }

        [JsonPropertyName("psddocid")]
        public object Psddocid { get; set; }
    }
}
