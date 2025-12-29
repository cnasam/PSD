namespace PSDMODULE.PSDModel.DateFormat
{
    public class RemoveSpecialCharacter
    {
        
        public static dynamic removeSpecialCharname(string b)
        {
            //special character removal//

            var name = b.Replace("[", " ").Replace("]", "").Replace("\"", "").Replace("\"", "").Replace("~", "").Replace("`", "").Replace("&", "").Replace("$", "").Replace("*", "").Replace("^", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("_", "").Replace("=", "").Replace("+", "").Replace("<", "").Replace(">", "").Replace("?", "").Replace("|", "").Replace("@", "").Replace("%", "").Replace("!", "").Replace("{", "").Replace("}", "").Replace(":", "").Replace(";", "").Replace("'", "").Replace(".", "").Replace("#", "").Replace(",", "").Replace("/", "").TrimStart(new char[] { '0', '1', '2' }).TrimEnd();
            return name;
        }
    }
}
