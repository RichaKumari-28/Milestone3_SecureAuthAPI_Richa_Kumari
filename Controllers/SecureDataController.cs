using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecureAuthAPI.Controllers
{
    [ApiController]
    [Route("api/secure-data")]
    public class SecureDataController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public IActionResult GetSecureData()
        {
            return Ok(new { message = "Secure data accessed successfully.", data = new { user_id = 1, secure_info = "This is some sensitive user data." } });
        }
    }
}