using BancaProject.ReqResModel;
using Microsoft.AspNetCore.Mvc;

namespace BancaProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpPost("UserLogin")]
        public string UserLogin(UserLoginReq LoginRequest)
        {
            string loginStatus = string.Empty;
            try
            {
                if (LoginRequest.UserName == "admin" && LoginRequest.UserPassword== "Admin@123")
                {
                    loginStatus = "Login successful!";
                }
                else
                {
                    loginStatus = "Invalid username or password.";
                }
            }
            catch(Exception ex)
            {
                loginStatus = ex.Message;
            }
            return loginStatus;
        }
    }
}
