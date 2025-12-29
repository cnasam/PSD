using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PSDMODULE.PSDModelClass.ReportPdf
{
    public class ReportEngine
    {

        public void GetPDFFile(string jsonData, string htmlTemplateFile, String PDFFile)
        {
            //merge json data file

            var mergedHtml = MergeJsonWithData(jsonData, htmlTemplateFile);
            PDFFactory.ConvertHtmlToPDFFile(mergedHtml, PDFFile);
        }


       


        public Byte[] GetPDFStream(string jsonData, string htmlTemplateFile)
        {
            //merge json data to convert pdf

            var mergedHtml = MergeJsonWithData(jsonData, htmlTemplateFile);
            return PDFFactory.ConvertHtmlToPDFStream(mergedHtml);
        }

        private string MergeJsonWithData(string jsonData, string htmlTemplateFile)
        {
            // Deserialize the JSON data object
            var dataObject = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonData);

            // Load the HTML template
            var template = LoadHtmlTemplate(htmlTemplateFile);

            // Merge the JSON data with the HTML template
            var mergedHtml = MergeDataWithTemplate(dataObject, template);

            return mergedHtml;
        }
        private string MergeJsonWithData(object jsonData, string htmlTemplateFile)
        {
            //merge json with data

            var Jsonstring=JsonConvert.SerializeObject(jsonData);
            var dataObject = JsonConvert.DeserializeObject<Dictionary<string, object>>(Jsonstring);

            // Load the HTML template
            var template = LoadHtmlTemplate(htmlTemplateFile);

            // Merge the JSON data with the HTML template
            var mergedHtml = MergeDataWithTemplate(dataObject, template);

            return mergedHtml;
        }

        private string LoadHtmlTemplate(string htmlTemplatePath)
        {
            // Read the HTML template from the file
            var template = File.ReadAllText(htmlTemplatePath);

            return template;
        }

        private string MergeDataWithTemplate(Dictionary<string, object> dataObject, string template)
        {
            // Replace placeholders in the template with corresponding values from the JSON data

            var analyzer = new JsonNodeAnalyzer();

            String Node = String.Empty;

            foreach (var key in dataObject.Keys)
            {
                //loop of data object

                var placeholder = $"{{{key}}}";
                var value = dataObject[key]?.ToString() ?? "";

                Node = dataObject[key]?.ToString();

                var nodeType = analyzer.GetNodeType(Node);

                switch (nodeType)
                {
                    //switch cases
                    case JsonNodeType.Leaf:
                        {
                            template = template.Replace(placeholder, value);
                            break;
                        }
                    case JsonNodeType.Parent:
                        {
                            template = MergeData(template, key, value);

                            break;
                        }
                    case JsonNodeType.Array:
                        {
                            StringBuilder NewBodyContent = new StringBuilder();
                            string StartMarker = $"<!-- <div id=\"{placeholder}\"> -->";
                            string EndMarker = $"<!-- </div id=\"{placeholder}\"> -->";

                            int StartPosition = template.IndexOf(StartMarker) + StartMarker.Length;
                            int ContentLength = template.IndexOf(EndMarker) - StartPosition;

                            string BodyContent = template.Substring(StartPosition, ContentLength);

                            // Deserialize the JSON array
                            var array = JsonConvert.DeserializeObject<dynamic[]>(value);

                            // Iterate through the JSON array item and Generate Rows
                            foreach (var item in array)
                            {

                                String Data = item.ToString();
                                BodyContent = MergeData(template.Substring(StartPosition, ContentLength), key, Data);

                                NewBodyContent.AppendLine(BodyContent);
                            }
                            // Replace Rows content
                            template = template.Replace(template.Substring(StartPosition, ContentLength), NewBodyContent.ToString());
                            break;
                        }
                }



            }

            return template;
        }

        private string MergeData(string template, string ParentKey, string Data)
        {
            //merging of data

            var childObject = JsonConvert.DeserializeObject<Dictionary<string, object>>(Data);
            string value;
            string placeholder;

            foreach (var label in childObject.Keys)
            {
                //foreach loop

                value = childObject[label]?.ToString() ?? "";
                placeholder = $"{{{ParentKey}}}.{{{label}}}";
                template = template.Replace(placeholder, value);
            }

            return template;
        }
    }
}
