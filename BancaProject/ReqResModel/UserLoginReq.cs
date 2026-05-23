namespace BancaProject.ReqResModel
{
    public class UserLoginReq
    {
        public required string CorrelationID { get; set; }
        public required string UserName { get; set; }
        public required string UserPassword { get; set; }
    }
}
