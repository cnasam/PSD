namespace PSDMODULE
{
    public class MyException:Exception
    {
        //exceptional case

        public MyException(string message, Exception innerException)
          : base(message, innerException)
        {

        }
    }
}
