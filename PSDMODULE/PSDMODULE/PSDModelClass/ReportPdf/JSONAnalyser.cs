using Newtonsoft.Json.Linq;

namespace PSDMODULE.PSDModelClass.ReportPdf
{
    public class JsonNodeAnalyzer
    {
        

        public JsonNodeType GetNodeType(string jsonString)
        {
            //jsontype mode in array//

            JToken token = JToken.Parse(jsonString);

            if (token.Type == JTokenType.Array)
            {
                //token type is array
                return JsonNodeType.Array;
            }
            else if (token.Type == JTokenType.Object)
            {
                //token type is object
                return JsonNodeType.Parent;
            }
            else
            {
                return JsonNodeType.Leaf;
            }
        }
    }

    public enum JsonNodeType
    {
        //enumeration of jsonnode

        Array,
        Parent,
        Leaf
    }
}