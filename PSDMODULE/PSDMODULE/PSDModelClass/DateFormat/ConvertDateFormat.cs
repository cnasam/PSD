using System.Globalization;

namespace PSDMODULE.PSDModelClass.DateFormat
{
    public class ConvertDateFormat
    {
        //date format conversion//

        public static string convertDateFormat(string dateString, string desiredFormat)
        {
            //date time conversion format

            string[] supportedFormats = { "yyyy-MM-dd", "MM/dd/yyyy", "yyyy-MM-ddTHH:mm:ss", "dd/M/yyyy", "dd-MM-yyyy" };
            foreach (string format in supportedFormats)
            {
                if (DateTime.TryParseExact(dateString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                {
                    //try parse extract

                    return parsedDate.ToString(desiredFormat);
                }
            }
            throw new MyExceptionMessage("Unsupported date format");
            //throw new Exception("Unsupported date format");
        }
    }
}
