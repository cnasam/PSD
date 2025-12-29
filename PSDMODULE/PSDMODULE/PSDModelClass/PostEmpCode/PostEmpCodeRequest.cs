namespace PSDMODULE.PSDModelClass.PostEmpCode
{
    public class PostEmpCodeRequest:Request
    {
        public PostEmpCodeRequest()
        {
            //requesttype of request class

            PostEmpCodeRequest.Requesttype = "PostEmpcode";
        }
        public PostEmpCodeApi Data { get => (PostEmpCodeApi)base.Data; set => base.Data = (PostEmpCodeApi)value; }
    }
}
